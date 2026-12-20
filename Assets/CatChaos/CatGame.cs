using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace CatChaos
{
    public enum RoundState { Title, Playing, Paused, Asleep, Caught }

    public sealed class CatGame : MonoBehaviour
    {
        public const float Duration = 180, PowerDuration = 16;
        public const int HomeBonus = 500;
        const string RecordKey = "CatChaos.HighScore";
        static readonly Vector3 StartPoint = new(0, .025f, -3.55f);
        public RoundState State { get; private set; }
        public bool Playing => State == RoundState.Playing;
        public bool NearBed => (transform.position - Bed.position).sqrMagnitude < 1.35f * 1.35f;
        public int Score { get; private set; }
        public int Record { get; private set; }
        public int Count { get; private set; }
        public int Total => items.Count + mischief.Total;
        public OwnerAI Owner { get; private set; }
        public int Catches { get; private set; }
        public bool Hiding => hideout != null;
        public bool NearBox => ClosestBox() != null;
        public float PenaltyNotice { get; private set; }
        public Quaternion Heading => orbit.Heading;
        public string TargetHint => mischief.Hint(transform.position);
        public bool OutOfLives => Catches >= 3;
        public const float PenaltySeconds = 15;
        public int Combo { get; private set; }
        public int BestCombo { get; private set; }
        public float TimeLeft { get; private set; }
        public float Power { get; private set; }
        public float ChainTime { get; private set; }
        public Transform Fish { get; private set; }
        public Transform Bed { get; private set; }
        public Camera View { get; private set; }
        public bool Muted { get; private set; }

        readonly List<HouseholdItem> items = new();
        CharacterController actor;
        CatVisual cat;
        CatAudio sound;
        CatHud hud;
        CatEffects effects;
        Volume portrait;
        DepthOfField focusBlur;
        Hideout[] boxes;
        Hideout hideout;
        Vector3 exitPoint;
        OrbitRig orbit;
        Mischief mischief;
        bool heardDoor, heardChase;
        Transform world;
        Vector3 motion, fishAnchor;
        float rise, grace, jumpQueue, swipeLeft, cameraBump, stageAge, recoil;
        bool grounded, mouseAttack;
        const float SwipeSeconds = .32f;
        const float Gravity = 25f;

        // Preserve the template scene and its URP settings. Other scenes are unaffected.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (SceneManager.GetActiveScene().path == "Assets/Scenes/SampleScene.unity")
                new GameObject("橘子 • Player").AddComponent<CatGame>();
        }

        void Awake()
        {
            View = Camera.main;
            SetLighting();
            world = new GameObject("猫猫拆家模拟器").transform;
            var room = Art.Node(world, "Apartment", Vector3.zero);
            Apartment.Build(room);
            mischief = new Mischief(world, ScoreItem);
            boxes = new[] { new Hideout(world,new(-3.8f,0,3.83f),0), new Hideout(world,new(2.06f,0,-1.52f),-8) };
            orbit = new OrbitRig(View,room,mischief);
            Owner = Art.Node(world,"主人",Vector3.zero).gameObject.AddComponent<OwnerAI>();
            Owner.Setup();
            Owner.Caught += CaughtByOwner;
            Sunlight.Dress(world);
            Props.Build(Art.Node(world, "Objects", Vector3.zero), Register, t => Fish = t, t => Bed = t);
            fishAnchor = Fish.position + Vector3.up * .09f;
            actor = gameObject.AddComponent<CharacterController>();
            actor.radius = .32f;
            actor.height = .85f;
            actor.center = Vector3.up * .44f;
            actor.skinWidth = .03f;
            actor.stepOffset = .19f;
            actor.minMoveDistance = 0;
            cat = Art.Node(transform, "Marmalade", Vector3.zero).gameObject.AddComponent<CatVisual>();
            sound = gameObject.AddComponent<CatAudio>();
            effects = new CatEffects(world);
            hud = new CatHud(this);
            Record = PlayerPrefs.GetInt(RecordKey, 0);
            ResetRound(false);
        }

        void SetLighting()
        {
            View.nearClipPlane = .06f;
            View.farClipPlane = 100;
            View.clearFlags = CameraClearFlags.SolidColor;
            View.backgroundColor = new Color(.73f,.86f,.94f);
            var data = View.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = true;
            data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            data.antialiasingQuality = AntialiasingQuality.High;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(.94f, .92f, .96f);
            RenderSettings.ambientEquatorColor = new Color(.76f, .72f, .70f);
            RenderSettings.ambientGroundColor = new Color(.64f,.46f,.38f);
            RenderSettings.reflectionIntensity = .24f;
            var sun = FindFirstObjectByType<Light>();
            sun.type = LightType.Directional;
            sun.useColorTemperature = false;
            sun.color = new Color(1, .915f, .798f);
            sun.intensity = 1.64f;
            sun.transform.rotation = Quaternion.LookRotation(new Vector3(-.43f,-1,-1.03f));
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = .67f;
            RenderSettings.sun = sun;
            var fill = new GameObject("Window reflection").AddComponent<Light>();
            fill.type = LightType.Directional;
            fill.color = new Color(1f, .94f, .91f);
            fill.intensity = .47f;
            fill.transform.rotation = Quaternion.LookRotation(new Vector3(.52f,-.29f,1));

            portrait = View.gameObject.AddComponent<Volume>();
            portrait.isGlobal = true;
            portrait.priority = 20;
            focusBlur = portrait.profile.Add<DepthOfField>();
            focusBlur.mode.Override(DepthOfFieldMode.Gaussian);
            focusBlur.gaussianMaxRadius.Override(1.42f);
            focusBlur.highQualitySampling.Override(true);
            focusBlur.gaussianStart.Override(3.4f);
            focusBlur.gaussianEnd.Override(5.8f);
        }

        void Register(Transform root, Vector3 size, int points, string label, bool fragile)
        {
            var prop = root.gameObject.AddComponent<HouseholdItem>();
            prop.Setup(this, size, points, fragile);
            items.Add(prop);
        }

        public void ResetRound(bool begin)
        {
            Time.timeScale = 1;
            actor.enabled = false;
            State = begin ? RoundState.Playing : RoundState.Title;
            mouseAttack = heardChase = heardDoor = false;
            stageAge = recoil = Power = ChainTime = grace = jumpQueue = swipeLeft = cameraBump = rise = 0;
            PenaltyNotice = Catches = 0;
            hideout = null;
            foreach (var box in boxes) box.Fold(false,1);
            Owner.ResetVisit();
            mischief.ResetAll();
            mischief.SetCloseup(!begin);
            orbit.Reset(StartPoint);
            grounded = true;
            motion = Vector3.zero;
            Combo = BestCombo = Score = Count = 0;
            TimeLeft = Duration;
            transform.position = StartPoint;
            cat.transform.rotation = Quaternion.Euler(0, begin ? 0 : 215, 0);
            Fish.gameObject.SetActive(true);
            Fish.position = fishAnchor;
            foreach (var item in items) item.ResetItem(begin);
            effects.Clear();
            hud.Clear();
            actor.enabled = begin;
            Physics.SyncTransforms();
            if (begin) sound.Meow();
        }

        public void Pause(bool pause)
        {
            State = pause ? RoundState.Paused : RoundState.Playing;
            Time.timeScale = pause ? 0 : 1;
        }

        public void ToggleAudio()
        {
            Muted = !Muted;
            GetComponent<AudioSource>().mute = Muted;
        }

        void OnApplicationFocus(bool focus)
        {
            if (!focus && Playing) Pause(true);
        }

        void OnDestroy()
        {
            if (State == RoundState.Paused) Time.timeScale = 1;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            var k = Keyboard.current;
            var mouse = Mouse.current;
            bool down = mouse != null && mouse.leftButton.wasPressedThisFrame;
            bool enter = k != null && (k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame);
            bool back = k != null && (k.escapeKey.wasPressedThisFrame || k.pKey.wasPressedThisFrame);
            if (k != null && k.mKey.wasPressedThisFrame) ToggleAudio();
            if (down && hud.Click(mouse.position.ReadValue())) return;
            if (down && Playing) mouseAttack = true;
            if (mouse == null || !mouse.leftButton.isPressed) mouseAttack = false;
            if (State == RoundState.Paused)
            {
                if (back || enter) Pause(false);
                else if (k != null && k.rKey.wasPressedThisFrame) ResetRound(true);
                return;
            }
            stageAge += dt;
            if (Fish.gameObject.activeSelf)
            {
                Fish.position = fishAnchor + Vector3.up * (.078f * Mathf.Sin(Time.time * 3));
                Fish.rotation = Quaternion.Euler(0, 30 * Mathf.Sin(Time.time * 1.7f), 0);
            }
            if (State == RoundState.Title)
            {
                mischief.Tick(dt);
                if (enter || k != null && k.spaceKey.wasPressedThisFrame) ResetRound(true);
            }
            else if (!Playing)
            {
                if (stageAge > .45f && (enter || k != null && k.rKey.wasPressedThisFrame)) ResetRound(true);
                else if (back) ResetRound(false);
            }
            else
            {
                if (back) { Pause(true); return; }
                int before = Mathf.CeilToInt(TimeLeft);
                TimeLeft = Mathf.Max(0, TimeLeft - dt);
                if (TimeLeft <= 0) { Finish(false); return; }
                if (before <= 11 && Mathf.CeilToInt(TimeLeft) < before) sound.Tick();
                Power = Mathf.Max(0, Power - dt);
                ChainTime = Mathf.Max(0, ChainTime - dt);
                if (ChainTime <= 0) Combo = 0;
                Vector3 axes = Vector3.zero;
                bool jump = false, attack = mouseAttack;
                if (k != null)
                {
                    if (k.wKey.isPressed || k.upArrowKey.isPressed) axes.z++;
                    if (k.sKey.isPressed || k.downArrowKey.isPressed) axes.z--;
                    if (k.dKey.isPressed || k.rightArrowKey.isPressed) axes.x++;
                    if (k.aKey.isPressed || k.leftArrowKey.isPressed) axes.x--;
                    jump = k.spaceKey.wasPressedThisFrame;
                    attack |= k.jKey.isPressed;
                }
                PenaltyNotice = Mathf.Max(0, PenaltyNotice - dt);
                orbit.Controls(k,mouse,dt);
                bool interact = k != null && k.eKey.wasPressedThisFrame;
                if (Hiding)
                {
                    if (interact || jump) ExitBox();
                }
                else
                {
                    MoveCat(Heading * axes.normalized, jump, attack, dt);
                    if (interact && NearBed) { Finish(true); return; }
                    if (interact && ClosestBox() is Hideout box) EnterBox(box);
                }
                foreach (var h in boxes) h.Fold(hideout == h,dt);
                mischief.Tick(dt);
                Owner.Tick(transform.position,Hiding,dt);
                if (Owner.Warning && !heardDoor) sound.Warning();
                if (Owner.Chasing && !heardChase) sound.Alarm();
                heardDoor = Owner.Warning;
                heardChase = Owner.Chasing;
            }
            float swipe = swipeLeft > 0 ? 1 - swipeLeft / SwipeSeconds : 0;
            cat.Pose(motion.magnitude / 4.6f, grounded, rise, swipe, State == RoundState.Asleep, Power > 0);
            effects.Animate(dt, transform.position, Power > 0);
        }

        Hideout ClosestBox()
        {
            foreach (var box in boxes)
            {
                Vector3 to = transform.position - box.Box.position;
                if (to.y < 1.1f && to.x * to.x + to.z * to.z < 1.52f * 1.52f) return box;
            }
            return null;
        }

        void EnterBox(Hideout box)
        {
            exitPoint = transform.position;
            actor.enabled = false;
            motion = Vector3.zero;
            swipeLeft = rise = grace = jumpQueue = 0;
            grounded = true;
            hideout = box;
            transform.position = box.Box.position + Vector3.up * .17f;
            cat.transform.rotation = box.Box.rotation * Quaternion.Euler(0,180,0);
            sound.Rustle();
        }

        void ExitBox()
        {
            hideout = null;
            transform.position = exitPoint + Vector3.up * .06f;
            actor.enabled = true;
            rise = 4;
            grounded = false;
            sound.Rustle();
        }

        void CaughtByOwner()
        {
            if (!Playing || Hiding) return;
            ++Catches;
            Combo = 0;
            Power = ChainTime = 0;
            TimeLeft = Mathf.Max(0,TimeLeft - PenaltySeconds);
            if (OutOfLives || TimeLeft <= 0) { Finish(false); return; }
            PenaltyNotice = 2.3f;
            cameraBump = .145f;
            sound.Scold();
        }

        void MoveCat(Vector3 axis, bool jump, bool attack, float dt)
        {
            grace = grounded ? .105f : grace - dt;
            jumpQueue = jump ? .13f : jumpQueue - dt;
            if (jumpQueue > 0 && grace > 0)
            {
                rise = Mathf.Sqrt(2 * Gravity * (Power > 0 ? 2.28f : 1.86f));
                grace = jumpQueue = 0;
                sound.Jump();
            }
            else if (grounded && rise < 0) rise = -2;
            recoil = Mathf.Max(0,recoil-dt);
            if (recoil <= 0)
                motion = Vector3.MoveTowards(motion, axis * (Power > 0 ? 6.3f : 4.6f), dt * (grounded ? 38 : 23));
            if (axis != Vector3.zero)
                cat.transform.rotation = Quaternion.RotateTowards(cat.transform.rotation,
                    Quaternion.LookRotation(axis), dt * 960);
            var flags = actor.Move(motion * dt + Vector3.up * ((rise - .5f * Gravity * dt) * dt));
            rise -= Gravity * dt;
            if ((flags & CollisionFlags.Above) != 0) rise = Mathf.Min(0, rise);
            bool landed = (flags & CollisionFlags.Below) != 0;
            if (landed && !grounded && rise < -5) effects.Dust(transform.position);
            grounded = landed;
            if (grounded) rise = -2;

            swipeLeft = Mathf.Max(0, swipeLeft - dt);
            if (attack && swipeLeft <= 0)
            {
                swipeLeft = SwipeSeconds;
                Swipe(axis == Vector3.zero ? cat.transform.forward : axis);
            }
            if (Fish.gameObject.activeSelf && (transform.position + Vector3.up * .58f - Fish.position).sqrMagnitude < .85f)
            {
                Fish.gameObject.SetActive(false);
                Power = PowerDuration;
                sound.Fish();
                effects.Burst(transform.position + Vector3.up, true);
            }
        }

        void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (motion.sqrMagnitude < 1 || !hit.rigidbody || !Playing) return;
            if (hit.rigidbody.TryGetComponent(out HouseholdItem prop))
                prop.Strike(motion.normalized, false, true);
        }

        void Swipe(Vector3 facing)
        {
            sound.Swipe();
            bool strong = Power > 0;
            float reach = strong ? 2.52f : 1.6f;
            Vector3 origin = transform.position + Vector3.up * .66f;
            effects.Claws(origin, facing, strong);
            bool fell = mischief.TelevisionFell;
            if (mischief.Swipe(transform.position,facing,strong))
            {
                Owner.Noise(transform.position, .23f);
                sound.Hit(false,0);
                cameraBump = .105f;
                // Jump clear of the toppling screen.
                if (!fell && mischief.TelevisionFell && transform.position.z < -3.65f)
                {
                    recoil = .17f;
                    motion = Vector3.forward * 5.65f;
                    rise = 5.7f;
                    grounded = false;
                    grace = 0;
                }
            }
            foreach (var item in items)
            {
                if (!item.gameObject.activeSelf) continue;
                Vector3 delta = item.Center - origin;
                if (Mathf.Abs(delta.y) > (strong ? 1.45f : 1.05f)) continue;
                delta.y = 0;
                if (delta.sqrMagnitude > reach * reach || Vector3.Dot(delta, facing) < -.22f) continue;
                item.Strike((delta.normalized + facing * 1.55f).normalized, strong);
                cameraBump = .06f;
            }
        }

        public void Shatter(Vector3 position) => effects.Burst(position, false);

        public void ScoreItem(string label, int value, Vector3 position, bool broken)
        {
            if (!Playing) return;
            int reward = value * (10 + Mathf.Min(Combo, 10)) / 10;
            Combo++;
            BestCombo = Mathf.Max(BestCombo, Combo);
            ChainTime = 2.6f;
            Count++;
            Score += reward;
            Owner.Noise(position, value >= 300 ? .46f : broken ? .32f : .145f);
            sound.Hit(broken, Combo);
            hud.Reward(position, label, reward);
        }

        void Finish(bool safe)
        {
            State = safe ? RoundState.Asleep : RoundState.Caught;
            stageAge = 0;
            motion = Vector3.zero;
            swipeLeft = rise = Power = 0;
            grounded = true;
            actor.enabled = false;
            if (safe)
            {
                Owner.ResetVisit();
                mischief.SetCloseup(true);
                transform.position = Bed.position + Vector3.up * .2f;
                cat.transform.rotation = Quaternion.Euler(0, 195, 0);
                Score += HomeBonus;
            }
            if (Score > Record)
            {
                Record = Score;
                PlayerPrefs.SetInt(RecordKey, Record);
                PlayerPrefs.Save();
            }
            sound.Finish(safe);
        }

        void LateUpdate()
        {
            if (State == RoundState.Paused) return;
            var lens = View.transform;
            portrait.weight = State == RoundState.Title || State == RoundState.Asleep ? 1 : 0;
            if (State == RoundState.Title)
            {
                float distance = Mathf.Max(1, 1.5f / View.aspect);
                focusBlur.gaussianStart.value = 2.95f * distance;
                focusBlur.gaussianEnd.value = focusBlur.gaussianStart.value + 2.4f;
                View.fieldOfView = 39;
                Vector3 focus = StartPoint + new Vector3(-.81f, .58f, .03f);
                lens.position = focus + new Vector3(.06f * Mathf.Sin(Time.time * .45f), .79f, -2.75f) * distance;
                lens.LookAt(focus);
                orbit.Reveal(transform.position,true);
                return;
            }
            float s = 1 - Mathf.Exp(-10 * Time.deltaTime);
            if (State == RoundState.Asleep)
            {
                Vector3 target = transform.position + new Vector3(-.55f,.46f,0);
                float distance = Mathf.Max(1, 1.45f / View.aspect);
                focusBlur.gaussianStart.value = 2.72f * distance;
                focusBlur.gaussianEnd.value = focusBlur.gaussianStart.value + 2.4f;
                lens.position = Vector3.Lerp(lens.position,
                    target + new Vector3(-.27f,1.12f,-2.17f) * distance, s * .52f);
                lens.rotation = Quaternion.Slerp(lens.rotation, Quaternion.LookRotation(target - lens.position), s);
                View.fieldOfView = Mathf.Lerp(View.fieldOfView, 39, s);
                orbit.Reveal(transform.position,true);
                return;
            }
            cameraBump = Mathf.MoveTowards(cameraBump, 0, Time.deltaTime * .53f);
            orbit.Follow(transform.position,Time.deltaTime,Power > 0,cameraBump,stageAge);
            orbit.Reveal(transform.position,false,Owner.AtDoor);
        }

        void OnGUI()
        {
            if (Event.current.type == EventType.Repaint) hud.Draw();
        }
    }
}
