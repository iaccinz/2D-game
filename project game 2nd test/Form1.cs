using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace project_game_2nd_test
{
    public class multi_image
    {
        public int x, y;
        public Rectangle src, dest;
        public Bitmap img;
        public List<multi_image> run = new List<multi_image>();
        public List<multi_image> idle = new List<multi_image>();
        public List<multi_image> dbjump = new List<multi_image>();
        public List<multi_image> fall = new List<multi_image>();
        public List<multi_image> attack = new List<multi_image>();
        public List<multi_image> hit = new List<multi_image>();

        public bool dir = false;
        public bool colision = false;
        public int iframe;
        public string action;
        public int health = 10;
    }
    public class objects
    {
        public int x, y;
        public Bitmap img;
        public List<objects> idle = new List<objects>();
        public List<objects> hit = new List<objects>();
        public List<objects> breaK = new List<objects>();
    }
    public class Map
    {
        public int x, y;
        public Bitmap img;
        public List<Map> idle = new List<Map>();
        public Rectangle src, dest;
        public bool colision = false;
        public bool hit = false;
        public bool visible = false;
        public int iframe=0;
    }
    public partial class Form1: Form
    {
        List<Map> map = new List<Map>();
        List<Map> tiles = new List<Map>();
        Rectangle srcRect = Rectangle.Empty;

        Bitmap image;
        Bitmap gemimg;
        Bitmap imgenemy;
        Bitmap imgenemy2;

        List<multi_image> heartt = new List<multi_image>();
        List<multi_image> gun = new List<multi_image>();
        List<multi_image> bullet = new List<multi_image>();
        List<multi_image> bullethero = new List<multi_image>();
        List<Map> obj = new List<Map>();
        List<Map> ladder = new List<Map>();
        List<Map> traps = new List<Map>();


        int flag = 0;
        int jumpct = 0;
        int change = 0;
        int health = 10;
        bool onbox;
        bool onladder;
        bool onlift;
        int scroll=0;


        int camviewX = 0;
        int camviewY = 0;
        int ctenemy = 0;
        int ctenemy2 = 0;
        int gemct = 1;
        int trapct = 0;
        int screenX = 0;
        multi_image hero = new multi_image();
        multi_image enemy_4 = new multi_image();
        multi_image enemy = new multi_image();
        multi_image laser = new multi_image();
        multi_image lgems = new multi_image();
        Map lift = new Map();
        Map level = new Map();


        multi_image bg = new multi_image();
        objects boxx = new objects();

        Bitmap off;
        
        Timer tt = new Timer();
        public Form1()
        {
            this.Size = new Size(1000, 640);
            this.MaximizeBox = false;
            this.MinimumSize = this.Size;
            this.MaximumSize = this.Size;

            this.BackColor = Color.DarkBlue;
            KeyDown += Form1_KeyDown;
            KeyUp += Form1_KeyUp;
            Paint += Form1_Paint;
            Load += Form1_Load;



            tt.Interval = 50;
            tt.Start();
            tt.Tick += Tt_Tick;
        }
        
        private void Form1_Load(object sender, EventArgs e)
        {
            this.Icon = new Icon("Jump.ico");
            off = new Bitmap(2000, this.ClientSize.Height);
            screenX = ClientSize.Width;
            drawobj();
            drawobjmulti();
            createtiles();
            createladder();
            createbackground();
            createlift();
            image = hero.idle[hero.iframe].img;
            createenemys();
            imgenemy = enemy_4.idle[enemy_4.iframe].img;
            imgenemy2 = enemy.idle[enemy.iframe].img;

            gunhero();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            drawdouble();
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (flag != 3)
            {
                if (e.KeyCode != Keys.Space)
                {
                    flag = 0;

                }
                if (e.KeyCode == Keys.L)
                {
                    laser.dir = false;
                }
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (flag != 3)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    multi_image pnn = new multi_image();
                    Bitmap pic = new Bitmap("1.png");
                    pnn.img = pic;
                    pnn.x = hero.x + 55;
                    pnn.y = hero.y + 15;
                    pnn.src = new Rectangle(0, 0, 10, 10);

                    bullethero.Add(pnn);
                }
                if (e.KeyCode == Keys.L)
                {
                    laser.dir = true;
                }

                if (e.KeyCode == Keys.U)
                {
                    change++;
                    if (change > 2)
                        change = 0;
                }


                if (e.KeyCode == Keys.Right)
                {
                    flag = 1;
                    hero.action = "run";
                    hero.x += 5;
                    gun[0].x += 5;
                }
                if (e.KeyCode == Keys.Left)
                {
                    hero.action = "run";
                    flag = 1;
                    hero.x -= 5;
                    gun[0].x -= 5;
                }
                if (e.KeyCode == Keys.Up)
                {
                    onladder = true;
                    gravity();
                    if (onladder == true)
                    {
                        hero.y -= 2;
                    }
                }
                if (e.KeyCode == Keys.Down && onladder == true)
                {
                    hero.y += 2;
                }
                if (e.KeyCode == Keys.Space)
                {
                    flag = 2;
                }
            }
        }

        private void Tt_Tick(object sender, EventArgs e)
        {
            trapct++;
            movehero();
            moveenemy();
            jump();
            gravity();
            camera();
            enemyattack();
            herohealth();
            movelift();
            attackhero();
            moveobj();
            obj_colision();
            drawdouble();
        }
        void jump()
        {
            if (flag == 2)
            {
                hero.iframe++;
                jumpct += 1;
                hero.y -= 20;
                if (hero.iframe >= 6)
                {
                    hero.iframe = 0;
                }
                if (jumpct >= 6)
                {
                    jumpct = 0;
                    flag = 3;
                }
            }
            if (flag == 3)
            {
                hero.iframe = 0;
                jumpct += 1;
                hero.y += 10;
                if (jumpct >= 12)
                {
                    jumpct = 0;
                    flag = 0;
                }
            }
        }
        void gravity()
        {
            for (int i = 0; i < map.Count; i++)
            {
                if (hero.y + 52 > map[i].y &&
                    hero.y + 52 <= map[i].y + 50 &&
                    hero.x + 52 > map[i].x &&
                    hero.x < map[i].x + 50 &&
                    map[i].colision == true)
                {
                    onbox = true;
                    break;
                }
                else
                {
                    if (!onladder && !onlift)
                        onbox = false;
                }
            }

            for (int i = 0; i < ladder.Count; i++) /// ladderrr
            {
                if (hero.x + 50 > ladder[i].x && hero.x < ladder[i].x + 50 && ladder[3].y <= hero.y + 50 && ladder[i].colision == true)
                {
                    onbox = true;
                    onladder = true;
                    break;
                }
                else
                {
                    onladder = false;
                }
            }

            if (onbox == false && flag < 2)
            {
                hero.y += 14;

            }
        }
        void camera()
        {
            if (hero.x + 200 > screenX - 140) 
            {
                scroll = 1;
            }
            else if (hero.x + 500 < screenX) 
            {
                if (camviewX < 0) 
                {
                    scroll = 2;
                }
                else 
                {
                    scroll = 0;
                }
            }
            else 
            {
                scroll = 0;
            }

            if (scroll == 1) 
            {
                camviewX -= 8;
                screenX += 8;
            }
            else if (scroll == 2) 
            {
                camviewX += 8;
                screenX -= 8;
            }
        }
        void drawobjmulti()
        {
            int x = 0;
            int ct = 0;
           
         
            for (int i = 0; i < 7; i++) 
            {
                Bitmap pic = new Bitmap("obj/traps/4.png");
                Map pnn = new Map();
                pnn.img = pic;
                pnn.x =20+ct;
                pnn.y = ClientSize.Height - 101;
                pnn.src = new Rectangle(x, 0, 48, 48);
                pnn.dest = new Rectangle(20 +ct, ClientSize.Height - 101, 50, 50);

                traps.Add(pnn);
                x += 48;
            }
            
        }
        void drawobj()
        {
            int x = 0, y = 0;
            int w = 0, h = 0;
            bool o = true;
            bool v = true;

            Bitmap offs = null;
            for (int i = 0; i < 3; i++)
            {
                if (i == 0)
                {
                    Bitmap pic = new Bitmap("obj/tree.png");
                    offs = pic;
                    x = ClientSize.Width / 2 + 200;
                    y = ClientSize.Height - 168 - 50 - 150;
                    w = pic.Width + 150;
                    h = pic.Height + 150;
                    o = false;
                    v = true;
                }
                if (i == 1)
                {
                    Bitmap pic = new Bitmap("obj/2.png");
                    offs = pic;
                    x = ClientSize.Width / 2 + 110;
                    y = ClientSize.Height - 310;
                    w = pic.Width;
                    h = pic.Height;
                    o = true;
                    v = true;
                }
                if (i == 2)
                {
                    Bitmap pic = new Bitmap("obj/1.png");
                    offs = pic;
                    x = hero.x+110;
                    y = hero.y +67;
                    w = pic.Width;
                    h = pic.Height;
                    o = true;
                    v = false;
                }
                Map pnn = new Map();
                offs.MakeTransparent(offs.GetPixel(0, 0));
                pnn.img = offs;
                pnn.src = new Rectangle(0, 0, offs.Width, offs.Height);
                pnn.dest = new Rectangle(x, y, w, h);
                pnn.colision = o;
                pnn.x = x;
                pnn.y = y;
                pnn.visible = v;
                obj.Add(pnn);
                o = false;
            }
        }
        void moveobj()
        {
            for(int i=0;i<7;i++)
            {
                if (traps[i].iframe >= 6)
                {
                    traps[i].iframe = 0;
                }
                traps[i].iframe++;
            }

            lgems.iframe++;
            if (lgems.iframe>=6)
            {
                lgems.iframe=0;
            }
        }
        void obj_colision()
        {
            if(hero.y + 52 > lgems.y &&
                    hero.y + 52 <= lgems.y + 50 &&
                    hero.x + 52 >lgems.x &&
                    hero.x < lgems.x + 50 &&
                    lgems.colision == true)
            {
                Bitmap pic = new Bitmap("obj/no/Number_0" + gemct + ".png");
                level.img = pic;
                level.src = new Rectangle(0, 0, 17, 17);
                level.dest = new Rectangle(250,5,50,50);
                lift.colision = true;
                gemct++;
                lgems.idle.Clear();
                lgems.colision = false;
            }
        }
        void createtiles()
        {
            for (int i = 0; i < 10; i++)
            {
                Bitmap pic = new Bitmap("map/" + i + ".png");
                // Bitmap picd = new Bitmap("map/1.png");

                Map pnn = new Map();
                pnn.img = pic;
                if (i == 7 || i == 9)
                {
                    pnn.colision = true;
                }
                tiles.Add(pnn);
            }
        }
        void createlift()
        {
            Bitmap pic = new Bitmap("obj/lift.png");
            lift.img = pic;
            lift.src = new Rectangle(0, 0, 100, 30);
            lift.dest = new Rectangle(100, 500, 150, 60);
            lift.x = 155;
            lift.y = 300;
            lift.colision = false;
        }
        void movelift()
        {
            if (lift.y > 500)
                lift.hit = true;

            if (lift.y < 50)
                lift.hit = false;

            if (lift.hit)
                lift.y -= 2;

            if (!lift.hit)
                lift.y += 2;

            if (onlift)
                hero.y = lift.y-20;
        }
        void createladder()
        {
            int y = 0;
            for (int i = 0; i < 4; i++)
            {
                Bitmap pic = new Bitmap("obj/ladder/" + i + ".png");
                pic.MakeTransparent(pic.GetPixel(0, 0));
                Map pnn = new Map();
                pnn.img = pic;
                pnn.x = ClientSize.Width / 2 - 43;
                pnn.y = ClientSize.Height - 100 - y;

                pnn.src = new Rectangle(0, 0, 32, 32);
                pnn.dest = new Rectangle(ClientSize.Width / 2 - 43, ClientSize.Height - 100 - y, 50, 50);
                pnn.colision = true;
                y += 50;
                ladder.Add(pnn);
            }

        }
        void createbackground()
        {
            StreamReader SR = new StreamReader("map.txt");
            int x = 0, y = 0;
            while (!SR.EndOfStream)
            {
                string line = SR.ReadLine();
                string[] temp = line.Split(' ');

                for (int i = 0; i < 40; i++)
                {
                    Map m = new Map();
                    m.img = tiles[int.Parse(temp[i])].img;
                    m.colision = tiles[int.Parse(temp[i])].colision;
                    m.y = y;
                    m.x = x;
                    map.Add(m);
                    x += 50;
                }
                y += 50;
                x = 0;
            }
            SR.Close();
            x = 0;
            for (int i = 0; i < health; i++)
            {
                Bitmap pic = new Bitmap("heart.jpg");
                pic.MakeTransparent(pic.GetPixel(0, 0));
                multi_image pnn = new multi_image();
                pnn.img = pic;
                pnn.x = 10 + x;
                pnn.y = 10;
                pnn.src = new Rectangle(0, 0, 736, 490);
                x += 20;
                heartt.Add(pnn);
            }
            createhero();

        }
        void createhero()
        {
            Bitmap idle = new Bitmap("main_char/" + 2 + "/Idle.png");
            Bitmap run = new Bitmap("main_char/" + 2 + "/Run.png");
            Bitmap dbjump = new Bitmap("main_char/" + 2 + "/Double_jump.png");
            Bitmap fall = new Bitmap("main_char/" + 2 + "/fall.png");
            hero.x = 50;
            hero.y = 50;
            int x = 0;
            for (int i = 0; i < 11; i++)
            {
                multi_image pnn = new multi_image();
                pnn.img = idle;
                pnn.dest = new Rectangle(50, 50, 50, 50);
                pnn.src = new Rectangle(0 + x, 0, 32, 32);
                pnn.x = 500;
                pnn.y = 300;
                x += 32;
                hero.idle.Add(pnn);
            }
            x = 0;
            for (int i = 0; i < 12; i++)
            {
                multi_image pnn = new multi_image();
                pnn.img = run;
                pnn.dest = new Rectangle(500, 300, 100, 100);
                pnn.src = new Rectangle(0 + x, 0, 32, 32);
                pnn.x = 500;
                pnn.y = 300;
                x += 32;
                hero.run.Add(pnn);
            }
            x = 0;
            for (int i = 0; i < 6; i++)
            {
                multi_image pnn = new multi_image();
                pnn.img = dbjump;
                pnn.dest = new Rectangle(500, 300, 100, 100);
                pnn.src = new Rectangle(0 + x, 0, 32, 32);
                pnn.x = 500;
                pnn.y = 300;
                x += 32;
                hero.dbjump.Add(pnn);
            }
            for (int i = 0; i < 1; i++)
            {
                multi_image pnn = new multi_image();
                pnn.img = fall;
                pnn.dest = new Rectangle(500, 300, 100, 100);
                pnn.src = new Rectangle(0, 0, 32, 32);
                pnn.x = 500;
                pnn.y = 300;
                hero.fall.Add(pnn);
            }
        }
        void createenemys()
        {
            Bitmap idle = new Bitmap("4 Enemies/4/Idle.png");
            Bitmap atack = new Bitmap("4 Enemies/4/attack.png");
            Bitmap hit = new Bitmap("4 Enemies/4/Hit.png");

            Bitmap idle1 = new Bitmap("4 Enemies/1/Idle.png");
            Bitmap run = new Bitmap("4 Enemies/1/run.png");
            Bitmap hit1 = new Bitmap("4 Enemies/1/Hit.png");

            enemy_4.x = 500;
            enemy_4.y = 300;
            enemy_4.action = "idle";

            enemy.x = 1000;
            enemy.y = ClientSize.Height - 100;
            enemy.action = "idle";
            int x = 0;
            for (int i = 0; i < 11; i++)
            {
                multi_image pnn = new multi_image();
                pnn.img = idle;
                pnn.dest = new Rectangle(500, 300, 50, 50);
                pnn.src = new Rectangle(0 + x, 0, 48, 48);
                pnn.x = 500;
                pnn.y = 300;
                x += 48;
                enemy_4.idle.Add(pnn);
            }
            for (int i = 0; i < 11; i++)
            {
                multi_image pnn = new multi_image();
                pnn.img = idle1;
                pnn.dest = new Rectangle(1000, ClientSize.Height-100, 50, 50);
                pnn.src = new Rectangle(0 + x, 0, 48, 48);
                //pnn.x = 100;
                //pnn.y = cli;
                x += 48;
                enemy.idle.Add(pnn);
            }
            x = 0;
            for (int i = 0; i < 7; i++)
            {
                multi_image pnn = new multi_image();
                pnn.img = atack;
                pnn.dest = new Rectangle(500, 300, 50, 50);
                pnn.src = new Rectangle(0 + x, 0, 48, 48);
                pnn.x = 500;
                pnn.y = 300;
                x += 48;
                enemy_4.attack.Add(pnn);
            }
            for (int i = 0; i < 12; i++)
            {
                multi_image pnn = new multi_image();
                pnn.img = run;
                pnn.dest = new Rectangle(500, 300, 50, 50);
                pnn.src = new Rectangle(0 + x, 0, 48, 48);
                
                x += 48;
                enemy.run.Add(pnn);
            }
            for (int i = 0; i < 5; i++)
            {
                multi_image pnn = new multi_image();
                pnn.img = hit;
                pnn.dest = new Rectangle(500, 300, 50, 50);
                pnn.src = new Rectangle(0 + x, 0, 48, 48);
                pnn.x = 500;
                pnn.y = 300;
                x += 48;
                enemy_4.hit.Add(pnn);
            }
            for (int i = 0; i < 5; i++)
            {
                multi_image pnn = new multi_image();
                pnn.img = hit1;
                pnn.dest = new Rectangle(500, 300, 50, 50);
                pnn.src = new Rectangle(0 + x, 0, 48, 48);
               
                x += 48;
                enemy.hit.Add(pnn);
            }
        }
        void gunhero()
        {
            Bitmap pic = new Bitmap("guns/1 Icons/Icon29_40.png");
            multi_image pnn = new multi_image();
            pnn.img = pic;
            pnn.x = hero.x + 35;
            pnn.y = hero.y + 10;
            pnn.src = new Rectangle(0, 0, 32, 32);
            gun.Add(pnn);

            Bitmap picc = new Bitmap("4_1.png");
            laser.img = picc;
            laser.x = hero.x + 40;
            laser.y = hero.y;
            laser.src = new Rectangle(0, 0, 288, 48);
        }
        void attackhero()
        {

            if(hero.x + laser.img.Width > enemy_4.x && hero.x < enemy_4.x  &&
               hero.y > enemy_4.y && hero.y < enemy_4.y + 40 && laser.dir==true)
            {
                enemy_4.action = "hit";
                enemy_4.health--;
            }
            for (int i = 0; i < bullethero.Count; i++)
            {
                bullethero[i].x += 10;

                for (int j = 0; j < obj.Count; j++)
                {
                    if (bullethero[i].x >= obj[j].x && bullethero[i].x <= obj[j].x + 60 &&
                        bullethero[i].y >= obj[j].y && bullethero[i].y <= obj[j].y + 60 &&
                        obj[j].colision == true)
                    {
                        gem(j);
                        if (gemct<2)
                        {
                            obj[j].visible = true;
                            obj[j].colision = true;
                        }
                        break;
                    }
                }
                if ((bullethero[i].x > enemy_4.x && bullethero[i].x < enemy_4.x + 40 &&
                   bullethero[i].y - 10 > enemy_4.y && bullethero[i].y < enemy_4.y + 40) && enemy_4.action != "" )
                {
                    bullethero.RemoveAt(i);
                    enemy_4.action = "hit";
                    enemy_4.health--;
                }
            }

            if (enemy_4.health < 0)
            {
                enemy_4.action = "";
            }
        }
        void gem(int j)
        {
            int x = 0;
            if (lgems.idle.Count == 0)
            {
                Bitmap pic = new Bitmap("obj/gems/" + (gemct +2)+ ".png");
                for (int i = 0; i < 7; i++)
                {
                    multi_image pnn = new multi_image();
                    pnn.img = pic;
                    pnn.dest = new Rectangle(obj[j].x, obj[j].y, 20, 20);
                    pnn.src = new Rectangle(0 + x, 0, 16, 16);
                   
                    lgems.idle.Add(pnn);
                    lgems.x = obj[j].x;
                    lgems.y = obj[j].y;
                    lgems.colision = true;
                    x += 16;
                }
                obj.RemoveAt(j);
            }

            //gemct++;
        }
        void movehero()
        {
            hero.iframe++;
            if ( lift.x < hero.x + 40 && lift.x + 100 > hero.x &&
                hero.y + 50 >= lift.y && hero.y + 50 <= lift.y + 10 && onbox==false && lift.colision==true )
            {
                hero.y = lift.y - 20;

                //MessageBox.Show("f");
                onbox = true;
                onlift = true;
            }
            else 
            {
                if(hero.x>lift.x+lift.img.Width || hero.x<lift.x)
                {
                    onlift = false;
                }
            }
            switch (flag)
            {
                case 0:
                    if (hero.iframe >= 11 && change == 0)
                    {
                        hero.iframe = 0;
                    }
                    if (hero.iframe >= 22 && change == 1)
                    {
                        hero.iframe = 11;
                    }
                    if (hero.iframe >= 33 && change == 2)
                    {
                        hero.iframe = 22;
                    }
                    image = hero.idle[hero.iframe].img;
                    srcRect = hero.idle[hero.iframe].src;

                    break;
                case 1:
                    if (hero.iframe >= 12 && change == 0)
                    {
                        hero.iframe = 0;
                    }
                    if (hero.iframe >= 24 && change == 1)
                    {
                        hero.iframe = 12;
                    }
                    if (hero.iframe >= 36 && change == 2)
                    {
                        hero.iframe = 24;
                    }
                    image = hero.run[hero.iframe].img;
                    srcRect = hero.run[hero.iframe].src;
                    break;
                case 2:
                    jump();
                    image = hero.dbjump[hero.iframe].img;
                    srcRect = hero.dbjump[hero.iframe].src;
                    break;
                case 3:
                    image = hero.fall[0].img;
                    srcRect = hero.fall[0].src;
                    break;
            }
            if(hero.y > ClientSize.Height-100)
            {
              //  hero.y -= 1;
            }
            if (hero.y > 1000)
            {
                hero.y =ClientSize.Height-300;
            }
        }
        void moveenemy()
        {
            if (enemy_4.action == "idle")
            {
                enemy_4.iframe++;
                if (enemy_4.iframe + 1 > enemy_4.idle.Count)
                {
                    enemy_4.iframe = 0;
                }

                if (enemy_4.x > 550)
                {
                    enemy_4.dir = false;
                }
                if (enemy_4.x < 450)
                {
                    enemy_4.dir = true;
                }

                if (enemy_4.dir == false)
                {
                    enemy_4.x -= 2;

                }
                if (enemy_4.dir == true)
                {
                    enemy_4.x += 2;
                }
                imgenemy = enemy_4.idle[enemy_4.iframe].img;
            }
            if (enemy_4.action == "attack")
            {
                enemy_4.iframe++;
                if (enemy_4.iframe + 1 > enemy_4.attack.Count)
                {
                    enemy_4.iframe = 0;
                    enemy_4.action = "idle";
                }
                imgenemy = enemy_4.attack[enemy_4.iframe].img;
            }
            if (enemy_4.action == "hit")
            {
                enemy_4.iframe++;
                if (enemy_4.iframe + 1 > enemy_4.hit.Count)
                {
                    enemy_4.iframe = 0;
                    enemy_4.action = "idle";
                }
                imgenemy = enemy_4.hit[enemy_4.iframe].img;
            }



            if (enemy.action == "idle")
            {
                enemy.iframe++;
                if (enemy.iframe + 1 > enemy.idle.Count)
                {
                    enemy.iframe = 0;
                }

                if (enemy.x > 1500)
                {
                    enemy.dir = false;
                }
                if (enemy.x < 1200)
                {
                    enemy.dir = true;
                }

                if (enemy.dir == false)
                {
                    enemy.x -= 2;

                }
                if (enemy.dir == true)
                {
                    enemy.x += 2;
                }
                imgenemy2 = enemy.idle[enemy.iframe].img;
            }
            if (enemy.action == "run")
            {
                enemy.iframe++;
                if (enemy.iframe + 1 > enemy.run.Count)
                {
                    enemy.iframe = 0;
                    //enemy.action = "idle";
                }
                imgenemy2 = enemy.run[enemy.iframe].img;
            }
            if (enemy.action == "hit")
            {
                enemy.iframe++;
                if (enemy.iframe + 1 > enemy.hit.Count)
                {
                    enemy.iframe = 0;
                    enemy.action = "idle";
                }
                imgenemy2 = enemy.hit[enemy.iframe].img;
            }
        }
        void enemyattack()
        {
            if (hero.y - 25 < enemy_4.y &&
               hero.y + 25 > enemy_4.y &&
               hero.x < enemy_4.x
               && enemy_4.action != "")
            {
                enemy_4.action = "attack";
                ctenemy++;
            }

            if (hero.y - 25 < enemy.y &&
              hero.y + 25 > enemy.y &&
              hero.x < enemy.x && hero.x+300 > enemy.x
              && enemy.action != "")
            {
                enemy_4.action = "run";
                ctenemy2++;
            }

            if (enemy_4.action == "attack" && ctenemy % 10 == 0)
            {
                Bitmap bul1 = new Bitmap("4 Enemies/4/Cannonball1.png");
                Bitmap bul2 = new Bitmap("4 Enemies/4/Cannonball2.png");
                multi_image pnn = new multi_image();

                pnn.img = bul1;
                pnn.x = enemy_4.x + 3;
                pnn.y = enemy_4.y + 27;
                pnn.src = new Rectangle(0, 0, 10, 10);

                bullet.Add(pnn);
            }
            for (int i = 0; i < bullet.Count; i++)
            {
                bullet[i].x -= 4;
            }


            if (enemy.action == "run" && ctenemy2 % 10 == 0)
            {
                Bitmap n = new Bitmap("6 Traps/2.png");
                multi_image pnn = new multi_image();

                pnn.img = n;
                pnn.x = enemy.x + 3;
                pnn.y = enemy.y + 27;
                pnn.src = new Rectangle(0, 0, 48, 48);

                bullet.Add(pnn);
            }
            for (int i = 0; i < bullet.Count; i++)
            {
                bullet[i].x -= 4;
            }
        }
        void herohealth()   
        {
            for (int i = 0; i < bullet.Count; i++)
            {
                if (bullet[i].x > hero.x && bullet[i].x < hero.x + 40 &&
                   bullet[i].y - 10 > hero.y && bullet[i].y < hero.y + 40 && enemy_4.action!="")
                {
                    bullet.RemoveAt(i);
                    heartt.RemoveAt(hero.health - 1);
                    hero.health--;
                }
            }
            for (int i = 0; i < traps.Count; i++)
            {
                if (traps[i].x+270 > hero.x && traps[i].x < hero.x + 40 &&
                  traps[i].y + 10 > hero.y && traps[i].y < hero.y + 40 && trapct % 14 == 0 && onlift==false)
                {
                    heartt.RemoveAt(hero.health - 1);
                    hero.health--;
                    break;
                }
            }
            if (hero.health == 0)
            {
                MessageBox.Show("Game Over!");
                
            }
        }
        void drawscene(Graphics g)
        {
            g.Clear(Color.White);
            int x = 0, y = 0;

            for (int i = 0; i < 12; i++)
            {
                for (int j = 0; j < 40; j++)
                {
                    g.DrawImage(map[1].img, new Rectangle(x, y, 50, 50), new Rectangle(0, 0, 32, 32), GraphicsUnit.Pixel);
                    x += 50;
                }
                x = 0;
                y += 50;
            }

            x = 0;
            y = 0;
            for (int i = 0; i < 480; i++)
            {
                if (i % 40 == 0 && i > 0)
                {
                    x = 0;
                    y += 50;
                }
                g.DrawImage(map[i].img, new Rectangle(x, y, 50, 50), new Rectangle(0, 0, 32, 32), GraphicsUnit.Pixel);
                x += 50;
            }
            if (enemy_4.health > 0)
            {
                g.DrawImage(imgenemy, new Rectangle(enemy_4.x, enemy_4.y, 50, 50), enemy_4.idle[enemy_4.iframe].src, GraphicsUnit.Pixel);
            }
            if (enemy.health > 0)
            {
                g.DrawImage(imgenemy2, new Rectangle(enemy.x, enemy.y, 50, 50), enemy_4.idle[enemy.iframe].src, GraphicsUnit.Pixel);
            }
            for (int i = 0; i < obj.Count; i++)
            {
                if (obj[i].visible==true)
                g.DrawImage(obj[i].img, obj[i].dest, obj[i].src, GraphicsUnit.Pixel);
            }
            for (int i = 0; i < ladder.Count; i++)
            {
                g.DrawImage(ladder[i].img, ladder[i].dest, ladder[i].src, GraphicsUnit.Pixel);
            }
            if(gemct>=2)
            {
                g.DrawImage(lift.img,new Rectangle(lift.x,lift.y,150,50), lift.src, GraphicsUnit.Pixel);
            }
            if(level.img!=null)
            g.DrawImage(level.img, level.dest, level.src, GraphicsUnit.Pixel);

            int ct = 0;
            for(int j=0;j<10;j++)
            {
                for (int i = 0; i < 6; i++)
                {
                    g.DrawImage(traps[traps[i].iframe].img,new Rectangle(5+ct,ClientSize.Height-100,50,50), traps[traps[i].iframe].src, GraphicsUnit.Pixel);
                }
                ct += 30;
            }
               
                
            
            if (lgems.idle.Count != 0)
            {
                g.DrawImage(lgems.idle[lgems.iframe].img, lgems.idle[lgems.iframe].dest, lgems.idle[lgems.iframe].src, GraphicsUnit.Pixel);
            }
            g.DrawImage(image, new Rectangle(hero.x, hero.y, 50, 50), srcRect, GraphicsUnit.Pixel);

            for (int i = 0; i < heartt.Count; i++)
            {
                g.DrawImage(heartt[i].img, new Rectangle(heartt[i].x-camviewX, heartt[i].y, 49, 32), heartt[i].src, GraphicsUnit.Pixel);
            }

            if (laser.dir == true)
            {
                g.DrawImage(laser.img, new Rectangle(hero.x + 40, hero.y, 500, 50), laser.src, GraphicsUnit.Pixel);
            }

            for (int i = 0; i < bullet.Count; i++)
            {
                g.DrawImage(bullet[i].img, new Rectangle(bullet[i].x, bullet[i].y, 10, 10), bullet[i].src, GraphicsUnit.Pixel);
            }
            for (int i = 0; i < bullethero.Count; i++)
            { 
                g.DrawImage(bullethero[i].img, new Rectangle(bullethero[i].x, bullethero[i].y, 10, 10), bullethero[i].src, GraphicsUnit.Pixel);
            }
            for (int i = 0; i < gun.Count; i++)
            {
                g.DrawImage(gun[i].img, new Rectangle(hero.x + 35, hero.y + 10, 32, 32), new Rectangle(0, 0, 32, 32), GraphicsUnit.Pixel);
            }
        }
        void drawdouble()
        {
            Graphics g = Graphics.FromImage(off);
            drawscene(g);
            Graphics g2 = this.CreateGraphics();
            
            g2.DrawImage(off, camviewX, camviewY);
        }
    }
}

