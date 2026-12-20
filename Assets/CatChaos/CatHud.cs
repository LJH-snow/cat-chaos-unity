using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CatChaos
{
    // Draw the overlay in a 1280x720 safe area, with extra space on wider or taller screens.
    public sealed class CatHud
    {
        static Color32 Rgb(byte r, byte g, byte b, byte a = 255) => new(r,g,b,a);
        static readonly Color Ink = Rgb(70,38,34), Cream = Rgb(255,246,216),
            Gold = Rgb(255,194,62), Orange = Rgb(249,101,43), Aqua = Rgb(99,229,207),
            Chocolate = Rgb(57,32,29,222), Shadow = Rgb(58,28,21,84);
        readonly CatGame game;
        readonly Font font;
        GUIStyle type;
        float Scale => Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
        float W => Screen.width / Scale;
        float H => Screen.height / Scale;
        Rect Primary => new(W * .265f - 155, H * .5f + 114, 310, 76);
        Rect Secondary => new(W * .265f - 155, H * .5f + 211, 310, 48);
        Rect PauseRect => new(W-84, 28, 54, 54);
        Rect SoundRect => game.Playing ? new(W-148,28,54,54) : new(W-84,28,54,54);
        Rect QuitRect => new(W-128, H-66, 100, 42);
        Vector2 MousePos => Mouse.current == null ? Vector2.negativeInfinity :
            PointerPos(Mouse.current.position.ReadValue());
        Vector2 PointerPos(Vector2 pixels) => new(pixels.x / Scale, H - pixels.y / Scale);
        struct Points
        {
            public Vector3 where;
            public string text;
            public float time;
        }
        readonly List<Points> rewards = new();
        public CatHud(CatGame game)
        {
            this.game = game;
            font = Resources.Load<Font>("PawText");
        }

        public void Clear() => rewards.Clear();
        public void Reward(Vector3 world, string label, int value)
        {
            rewards.Add(new Points { where = world, text = label + "  +" + value, time = Time.time });
            if (rewards.Count > 4) rewards.RemoveAt(0);
        }

        public bool Click(Vector2 pixels)
        {
            Vector2 pos = PointerPos(pixels);
            if (SoundRect.Contains(pos))
            {
                game.ToggleAudio();
                return true;
            }
            if (game.Playing)
            {
                if (!PauseRect.Contains(pos)) return false;
                game.Pause(true);
            }
            else if (Primary.Contains(pos))
            {
                if (game.State == RoundState.Paused) game.Pause(false);
                else game.ResetRound(true);
            }
            else if (game.State != RoundState.Title && Secondary.Contains(pos)) game.ResetRound(false);
            else if (game.State == RoundState.Title && QuitRect.Contains(pos) && !Application.isEditor)
                Application.Quit();
            else return false;
            return true;
        }

        static void Fill(Rect rect, Color color, float radius = 0)
        {
            GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, color.linear, 0, radius);
        }
        static void Disc(float x, float y, float r, Color c) => Fill(new(x-r,y-r,2*r,2*r),c,r);
        // Rotate in logical UI coordinates before scaling to the actual Game view.
        static void Rotate(float degrees, Vector2 pivot)
        {
            GUI.matrix *= Matrix4x4.TRS(pivot, Quaternion.Euler(0,0,degrees), Vector3.one) *
                Matrix4x4.Translate(-pivot);
        }
        static void Stroke(Vector2 a, Vector2 b, float thickness, Color c)
        {
            var saved = GUI.matrix;
            Vector2 d = b-a;
            Rotate(Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg, a);
            Fill(new Rect(a.x, a.y-thickness*.5f, d.magnitude,thickness),c,thickness*.5f);
            GUI.matrix = saved;
        }

        void Text(Rect rect, string text, int size, Color color, TextAnchor alignment = TextAnchor.MiddleCenter)
        {
            type.alignment = alignment;
            type.fontSize = size;
            type.normal.textColor = color;
            GUI.Label(rect, text, type);
        }

        static void Paw(float x,float y,float scale,Color color,float tilt=-16)
        {
            var saved = GUI.matrix;
            Rotate(tilt, new Vector2(x,y));
            Disc(x-6*scale,y+7*scale,8.3f*scale,color);
            Disc(x+6*scale,y+7*scale,8.3f*scale,color);
            Disc(x,y+2*scale,9*scale,color);
            for (int i = 0; i < 4; i++)
                Disc(x+(i-1.5f)*10.1f*scale,y-(i is 0 or 3 ? 5 : 13)*scale,4.5f*scale,color);
            GUI.matrix = saved;
        }

        void Button(Rect r, string label, bool primary)
        {
            bool hot = r.Contains(MousePos);
            if (hot) r.y -= 3;
            var edge = r;
            edge.y += primary ? 6 : 3;
            Fill(edge,Ink,r.height/2);
            Fill(r,Ink,r.height/2);
            r = new Rect(r.x+3,r.y+3,r.width-6,r.height-6);
            Fill(r,primary ? hot ? Rgb(255,219,82) : Gold : Cream,r.height/2);
            if (primary)
            {
                Stroke(new(r.x+25,r.y+15),new(r.x+65,r.y+15),4,Cream);
                Paw(r.x+47,r.center.y+2,.86f,Ink);
                Text(new Rect(r.x+24,r.y,r.width-18,r.height),label,33,Ink);
            }
            else Text(r,label,21,Ink);
        }

        void Sound()
        {
            Rect r = SoundRect;
            var a = r.center;
            Fill(r, r.Contains(MousePos) ? Ink : Chocolate, 27);
            Fill(new Rect(a.x-13,a.y-5,9,11),Cream,2);
            for (int i=0; i<3; i++)
                Fill(new Rect(a.x-9+3*i,a.y-6-2*i,4,12+4*i),Cream,1);
            if (game.Muted)
            {
                Stroke(a+new Vector2(5,-5),a+new Vector2(15,5),3,Gold);
                Stroke(a+new Vector2(5,5),a+new Vector2(15,-5),3,Gold);
            }
            else
            {
                Stroke(a+new Vector2(6,-5),a+new Vector2(6,5),3,Gold);
                Stroke(a+new Vector2(12,-9),a+new Vector2(12,9),3,Gold);
            }
        }

        public void Draw()
        {
            type ??= new GUIStyle { font = font, wordWrap = false, clipping = TextClipping.Overflow };
            Matrix4x4 saved = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(Scale,Scale,1));
            switch (game.State)
            {
                case RoundState.Title: Title(); break;
                case RoundState.Playing: InGame(); break;
                default: Results(); break;
            }
            Sound();
            GUI.matrix = saved;
        }

        void Title()
        {
            float x = W*.265f, y = H*.5f;
            var baseMatrix = GUI.matrix;
            Rotate(-5,new Vector2(x,y-82));
            string[] words = { "猫猫拆家", "模拟器" };
            for (int row=0; row<2; row++)
            {
                int size = row == 0 ? 105 : 91;
                var r = new Rect(x-292-(row == 0 ? 0 : 22),y-232+row*107,584,130);
                r.y += 9;
                Text(r,words[row],size,Ink);
                r.y -= 9;
                for (int i = 0; i < 16; i++)
                {
                    float a = i*Mathf.PI/8;
                    var stroke = r;
                    stroke.position += new Vector2(Mathf.Cos(a)*7,Mathf.Sin(a)*7+2);
                    Text(stroke,words[row],size,Ink);
                }
                Text(r,words[row],size,row == 0 ? Cream : Gold);
            }
            Paw(x+170,y-55,2.16f,Ink,24);
            Paw(x+170,y-57,1.76f,Gold,24);
            for(int i=0;i<3;i++)
            {
                Vector2 dir = Quaternion.Euler(0,0,206+i*26) * Vector3.right;
                Vector2 pos = new Vector2(x-206,y-209);
                Stroke(pos+dir*13,pos+dir*(i==1?47:36),9,Cream);
            }
            Fill(new Rect(x-114,y-274,228,50),Ink,25);
            Fill(new Rect(x-111,y-272,222,42),Rgb(20,116,112),21);
            Text(new Rect(x-111,y-273,222,42),"0.2   ·   主人来巡房",22,Cream);
            GUI.matrix = baseMatrix;
            Fill(new Rect(x-216,y+24,432,52),Chocolate,26);
            Text(new Rect(x-216,y+24,432,52),"3 分钟内拆家，躲开主人，回窝装睡！",22,Cream);
            Button(Primary,"开始捣蛋",true);
            string hint = game.Record > 0 ? "最高纪录   " + game.Record + " 分" : "按回车键开始";
            Fill(new Rect(x-105,y+221,210,40),Chocolate,20);
            Text(new Rect(x-105,y+221,210,40),hint,19,Cream);
            if (!Application.isEditor)
            {
                Fill(QuitRect,Chocolate,21);
                Text(QuitRect,"退出",19,Cream);
            }
        }

        void InGame()
        {
            Fill(new Rect(30,33,238,75),Shadow,24);
            Fill(new Rect(30,28,238,75),Cream,24);
            Disc(68,65,26,Gold);
            Paw(68,67,.87f,Ink);
            Text(new Rect(109,31,145,30),"拆家得分",16,Ink,TextAnchor.MiddleLeft);
            Text(new Rect(107,47,148,58),game.Score.ToString("N0"),36,Ink,TextAnchor.MiddleLeft);
            int seconds = Mathf.CeilToInt(game.TimeLeft);
            float mid = W*.5f;
            Color clock = seconds <= 15 ? Rgb(204,52,47) : Chocolate;
            Fill(new Rect(mid-91,27,182,64),clock,32);
            Disc(mid-56,59,18,Gold);
            Stroke(new(mid-56,47),new(mid-56,59),4,Ink);
            Stroke(new(mid-56,59),new(mid-48,63),4,Ink);
            Text(new Rect(mid-35,26,110,64),$"{seconds/60:00}:{seconds%60:00}",32,Cream);
            Fill(PauseRect,Chocolate,27);
            for(int i=0;i<2;i++) Fill(new Rect(W-66+i*12,44,6,22),Cream,3);
            Watch();
            if (game.Combo >= 2)
            {
                Fill(new Rect(37,202,174,48),Ink,20);
                Text(new Rect(37,200,174,44),game.Combo+" 连击  ×"+(1+Mathf.Min(10,game.Combo-1)*.1f).ToString("0.0"),21,Gold);
                Fill(new Rect(55,239,138*game.ChainTime/2.6f,5),Orange,3);
            }
            if (game.PenaltyNotice > 0)
            {
                Fill(new Rect(mid-146,105,292,46),Rgb(171,57,40),23);
                Text(new Rect(mid-146,105,292,46),"被抓了！扣 15 秒，连击中断",19,Cream);
            }
            else if (game.Power > 0)
            {
                Fill(new Rect(mid-108,105,216,42),Chocolate,21);
                Text(new Rect(mid-108,105,216,42),"超级猫爪   "+Mathf.CeilToInt(game.Power)+" 秒",21,Aqua);
            }
            if (game.Fish.gameObject.activeSelf && game.TimeLeft > 15)
            {
                var spot = game.View.WorldToViewportPoint(game.Fish.position + Vector3.up * .66f);
                if (spot.z > 0 && spot.x > .08f && spot.x < .92f && spot.y > .18f && spot.y < .84f)
                {
                    float x = spot.x*W, y = (1-spot.y)*H;
                    Fill(new Rect(x-61,y-20,122,35),Chocolate,17);
                    Text(new Rect(x-61,y-20,122,35),"跳上去吃鱼",17,Aqua);
                    Disc(x,y+21,3.5f,Aqua);
                }
            }

            DrawRewards();
            if (!game.NearBed) BedArrow();
            string tip = Prompt(seconds);
            if (!string.IsNullOrEmpty(tip))
            {
                float width = Mathf.Max(258, 23*tip.Length+54);
                var area = new Rect(mid-width/2,H-145,width,46);
                Fill(area,game.Hiding ? Rgb(16,106,101) : Ink,23);
                Text(area,tip,21,game.Hiding ? Cream : Gold);
            }
            Fill(new Rect(mid-473,H-78,946,54),Chocolate,25);
            Key(mid-455,78,"WASD","移动");
            Key(mid-314,55,"空格","跳跃");
            Key(mid-193,85,"J / 左键","挥爪");
            Key(mid-42,36,"E","互动");
            Key(mid+57,56,"右键","转向");
            Key(mid+178,53,"滚轮","缩放");
            Key(mid+296,35,"C","回正");
            Key(mid+390,31,"P","暂停");
        }

        string Prompt(int seconds)
        {
            if (game.Hiding) return "藏好了！按 E 或空格离开";
            if (game.NearBed) return "按 E 装睡结算  +500 分";
            if (game.NearBox) return "按 E 躲进纸箱";
            if (seconds <= 15) return "时间快到了，回窝装睡！";
            if (game.Count == game.Total) return "全拆完了，回窝装睡吧！";
            if (game.Owner.Chasing) return "快跳上高处，或按 E 躲进条纹纸箱！";
            if (game.Owner.Warning) return "有脚步声！快找条纹纸箱或跳上高处";
            return game.TargetHint;
        }

        Vector2 Direction(Vector3 point)
        {
            var local = Quaternion.Inverse(game.Heading) * (point - game.transform.position);
            return new Vector2(local.x,-local.z).normalized;
        }

        static void Arrow(Vector2 p,Vector2 d,Color color)
        {
            var side = new Vector2(-d.y,d.x);
            Stroke(p-d*10,p+d*10,4,color);
            Stroke(p+d*10,p+side*8,4,color);
            Stroke(p+d*10,p-side*8,4,color);
        }

        void Watch()
        {
            var owner = game.Owner;
            bool danger = owner.Chasing || owner.Warning;
            Color accent = danger ? Rgb(255,120,80) : owner.Suspicion > 0 ? Gold : Aqua;
            Fill(new Rect(30,113,238,76),Chocolate,21);
            if (owner.Present || owner.Warning)
                Arrow(new(55,137),Direction(owner.transform.position),accent);
            else
                for (int i=0;i<4;i++)
                    Fill(new Rect(43+i*6,148-i*5,4,7+i*5),accent,2);
            Text(new Rect(76,118,168,35),owner.Status,18,accent,TextAnchor.MiddleLeft);
            for (int i=0;i<3;i++)
            {
                float x=207+i*20;
                Disc(x,137,7.1f,game.Catches > i ? Rgb(251,101,70) : Cream);
                if (game.Catches > i)
                {
                    Stroke(new(x-3,134),new(x+3,140),2,Ink);
                    Stroke(new(x-3,140),new(x+3,134),2,Ink);
                }
            }
            float progress = owner.Present ? owner.Suspicion : owner.Alert;
            Fill(new Rect(46,161,206,11),Rgb(135,105,95),5);
            if (progress > 0) Fill(new Rect(46,161,Mathf.Max(9,206*progress),11),accent,5);
            if (!owner.Present) return;
            var pos = game.View.WorldToViewportPoint(owner.transform.position + Vector3.up * 2.57f);
            if (pos.z < 0 || pos.x < .06f || pos.x > .94f || pos.y < .23f || pos.y > .85f) return;
            float px=pos.x*W, py=(1-pos.y)*H;
            if (px < 323 && py < 260 || px > W-249 && py < 186) return;
            if (Mathf.Abs(px-W*.5f) < 160 && py < 174) return;
            var tag=new Rect(px-48,py-17,96,34);
            Fill(tag,owner.Chasing ? Rgb(202,59,40) : Chocolate,17);
            Text(tag,owner.Chasing ? "抓到你啦" : owner.Suspicion > 0 ? "谁在那？" : "主人",17,Cream);
        }

        void Key(float x, float width, string key, string label)
        {
            Fill(new Rect(x,H-68,width,34),Cream,10);
            Text(new Rect(x,H-68,width,34),key,18,Ink);
            Text(new Rect(x+width+10,H-70,54,38),label,18,Cream,TextAnchor.MiddleLeft);
        }

        void BedArrow()
        {
            var delta = game.Bed.position - game.transform.position;
            Fill(new Rect(W-193,103,163,48),Chocolate,24);
            Arrow(new Vector2(W-166,127),Direction(game.Bed.position),Gold);
            Text(new Rect(W-146,103,108,48),"猫窝 "+delta.magnitude.ToString("0.0")+"m",18,Cream);
        }

        void DrawRewards()
        {
            float lastY = 0;
            for(int i=rewards.Count-1;i>=0;i--)
            {
                var p = rewards[i];
                float age = Time.time-p.time;
                if (age > 1.24f) { rewards.RemoveAt(i); continue; }
                Vector3 screen = game.View.WorldToViewportPoint(p.where);
                float x = Mathf.Clamp(screen.x*W,175,W-175);
                float y = Mathf.Clamp((1-screen.y)*H-58-age*65,291,H-211);
                if (x < 364) x = 364;
                if (lastY != 0) y = Mathf.Min(y,lastY-37);
                lastY = y;
                float alpha = Mathf.Clamp01(4*(1.24f-age));
                var r = new Rect(x-90,y,180,34);
                Fill(r,new Color(Ink.r,Ink.g,Ink.b,alpha*.82f),17);
                Text(r,p.text,19,new Color(1,.87f,.45f,alpha));
            }
        }

        void Results()
        {
            bool paused = game.State == RoundState.Paused;
            bool safe = game.State == RoundState.Asleep;
            Fill(new Rect(0,0,W,H),Rgb(46,19,23,paused ? (byte)119 : (byte)47));
            float x = W*.265f, y = H*.5f;
            Fill(new Rect(x-221,y-258,442,560),Ink,45);
            Fill(new Rect(x-216,y-253,432,549),Cream,40);
            Disc(x,y-248,43,Ink);
            Disc(x,y-248,38,Gold);
            Paw(x,y-246,1.35f,Ink);
            string title = paused ? "中场休息" : safe ? "装睡成功！" : "被抓现行！";
            Text(new Rect(x-204,y-201,408,77),title,47,Ink);
            string caption = paused ? "按 P 继续，按 R 重新开始" :
                safe ? "回窝装睡  ·  额外奖励 +500" :
                game.OutOfLives ? "被抓 3 次，捣蛋时间结束" : "时间到了，下次记得回窝按 E";
            Text(new Rect(x-210,y-129,420,39),caption,20,Ink);
            Text(new Rect(x-202,y-89,404,89),game.Score.ToString("N0")+" 分",52,Orange);
            Text(new Rect(x-210,y+9,420,37),$"破坏 {game.Count} / {game.Total} 件     最高 {game.BestCombo} 连击",21,Ink);
            Text(new Rect(x-210,y+52,420,37),$"被抓 {game.Catches} / 3 次    最高纪录 {game.Record:N0} 分",18,Ink);
            if (paused)
            {
                float info = W*.723f;
                Fill(new Rect(info-227,y-147,454,294),Chocolate,30);
                Text(new Rect(info-221,y-123,442,50),"主人来巡房",30,Gold);
                Text(new Rect(info-220,y-60,440,38),"噪音满格会引来主人，安静时也会巡房。",19,Cream);
                Text(new Rect(info-220,y-18,440,38),"跳上高处，或靠近条纹纸箱按 E 躲藏。",19,Cream);
                Text(new Rect(info-220,y+24,440,38),"被抓扣 15 秒，第三次结束本局。",19,Cream);
                Text(new Rect(info-220,y+72,440,38),"右键拖动或 Q / F 转向，C 重置镜头",18,Aqua);
            }
            Button(Primary,paused ? "继续游戏" : "再来一局",true);
            Button(Secondary,"返回首页",false);
        }
    }
}
