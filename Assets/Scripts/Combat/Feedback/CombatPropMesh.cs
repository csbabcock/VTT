using System.Collections.Generic;
using UnityEngine;

namespace GameCore.Combat.Feedback
{
    // Local +Y follows the shaft. Grips are centred at the origin in metres.
    public sealed class CombatPropMesh
    {
        private readonly List<Vector3> _vertices = new();
        private readonly List<Color> _colors = new();
        private readonly List<int> _indices = new();
        private static readonly Color Gold = new(.91f,.49f,.095f,0);
        private static readonly Color Steel = new(.52f,.73f,.88f,0);
        private static readonly Color Dark = new(.024f,.046f,.09f,0);
        private static readonly Color Wood = new(.23f,.079f,.029f,0);
        private static readonly Color Jade = new(.045f,.93f,.58f,1);
        private static readonly Color Light = new(1,.71f,.21f,1);
        private static readonly Vector3 Y = Vector3.up;
        private static readonly Vector3 Z = Vector3.forward;
        internal static readonly Vector3 ShieldGrip = new(.145f, 0, -.11f);

        public static Mesh Build(CombatProp prop)
        {
            var b = new CombatPropMesh();
            b.Shape(prop);
            var mesh = new Mesh { name = prop.ToString() };
            mesh.SetVertices(b._vertices);
            mesh.SetColors(b._colors);
            mesh.SetTriangles(b._indices, 0);
            mesh.RecalculateNormals();
            return mesh;
        }

        private void Face(Vector3 a, Vector3 b, Vector3 c, Color color)
        {
            int i = _vertices.Count;
            _vertices.Add(a); _vertices.Add(b); _vertices.Add(c);
            for (int k = 0; k < 3; ++k) { _indices.Add(i+k); _colors.Add(color); }
        }

        private void Rod(Vector3 a, Vector3 b, float r, float end, Color color, int sides = 8)
        {
            var axis = (b-a).normalized;
            var u = Vector3.Cross(axis, Mathf.Abs(axis.z) > .9f ? Y : Z).normalized;
            var v = Vector3.Cross(axis,u);
            Vector3 At(int i)
            {
                float angle = 2*Mathf.PI*i/sides;
                return u*Mathf.Cos(angle) + v*Mathf.Sin(angle);
            }
            for (int i=0; i<sides; ++i)
            {
                var p = At(i);
                var q = At(i+1);
                if (r > 0)
                {
                    Face(a+p*r,a+q*r,b+p*end,color);
                    Face(a,a+q*r,a+p*r,color);
                }
                if (end > 0)
                {
                    Face(b+p*end,a+q*r,b+q*end,color);
                    Face(b,b+p*end,b+q*end,color);
                }
            }
        }

        private void Shaft(float a, float b, float r, Color color) => Rod(Y*a,Y*b,r,r,color);

        private void Grip()
        {
            Shaft(-.14f,.12f,.022f,Dark);
            for (int i=-5;i<=4;i++) Shaft(.023f*i,.023f*i+.005f,.024f,Wood);
            Shaft(-.15f,-.12f,.033f,Gold);
            Shaft(.105f,.13f,.033f,Gold);
        }

        private void Shape(CombatProp prop)
        {
            switch (prop)
            {
                case CombatProp.Sword:
                    Grip();
                    Rod(-Y*.15f,-Y*.21f,.042f,0,Gold,6);
                    foreach (int sign in new[]{-1,1})
                    {
                        Vector3 tip = new(sign*.17f,.18f,0);
                        Rod(Y*.14f,tip,.035f,.014f,Gold);
                        Rod(tip,tip+Y*.04f,.02f,0,Gold);
                    }
                    Rod(Y*.15f,Y*.86f,.056f,.034f,Steel,4);
                    foreach (int side in new[]{-1,1})
                        Rod(Y*.23f+Z*(side*.054f),Y*.81f+Z*(side*.036f),.008f,.002f,Dark,4);
                    Rod(Y*.86f,Y*1.04f,.034f,0,Steel,4);
                    Rod(-Z*.058f+Y*.16f,Z*.058f+Y*.16f,.032f,.032f,Jade,6);
                    break;
                case CombatProp.Axe:
                    Shaft(-.24f,.69f,.027f,Wood);
                    Grip();
                    Shaft(.45f,.69f,.04f,Gold);
                    foreach (int s in new[]{-1,1})
                    {
                        Vector3 core = new(0,.575f,.052f*s);
                        for (int i=0;i<8;i++)
                        {
                            Vector3 Edge(int j) => new(.244f-.073f*Mathf.Pow((j-4)/4f,2),.37f+.048f*j,0);
                            var a=Edge(i); var b=Edge(i+1);
                            var c=Vector3.Lerp(a,core,.2f); var d=Vector3.Lerp(b,core,.2f);
                            Face(core,c,d,Dark);
                            Face(a,b,c,Steel); Face(b,d,c,Steel);
                        }
                    }
                    Rod(Y*.57f,new(-.15f,.6f,0),.079f,0,Steel,4);
                    break;
                case CombatProp.Hammer:
                    Shaft(-.24f,.69f,.027f,Wood);
                    Grip();
                    Rod(new(-.16f,.7f,0),new(.16f,.7f,0),.092f,.072f,Steel,8);
                    Rod(new(-.16f,.7f,0),new(-.1f,.7f,0),.108f,.09f,Dark,8);
                    break;
                case CombatProp.Trident:
                    Shaft(-.24f,.93f,.022f,Wood);
                    Grip();
                    Rod(Y*.89f,Y*1.12f,.027f,.02f,Steel,6);
                    for (int s = -1; s <= 1; s++)
                    {
                        var basePoint = new Vector3(s * .055f, 1.03f, 0);
                        var tip = new Vector3(s * .055f, 1.36f - Mathf.Abs(s) * .08f, 0);
                        Rod(basePoint, tip, .019f, .006f, Steel, 5);
                    }
                    break;
                case CombatProp.Wand:
                case CombatProp.Staff:
                    bool staff = prop == CombatProp.Staff;
                    float h = staff ? .82f : .34f;
                    float radius = staff ? .069f : .033f;
                    Rod(-Y*(staff ? .89f : .14f),Y*h,.023f,.016f,Wood);
                    Grip();
                    Shaft(h-.08f,h,.026f,Gold);
                    Rod(Y*h,Y*(h+radius*1.4f),0,radius,Jade,6);
                    Rod(Y*(h+radius*1.4f),Y*(h+radius*3.3f),radius,0,Jade,6);
                    foreach (int s in new[]{-1,1})
                    {
                        Vector3 claw = new(s*radius*1.38f,h+radius,0);
                        Rod(Y*h,claw,.018f,.013f,Gold);
                        Rod(claw,claw+Y*radius*1.5f,.013f,0,Gold);
                    }
                    break;
                case CombatProp.Shield:
                    Rod(-Z*.035f,Z*.025f,.33f,.33f,Gold,16);
                    Rod(-Z*.043f,-Z*.034f,.30f,.30f,Wood,16);
                    Rod(ShieldGrip-Y*.09f,ShieldGrip+Y*.09f,.019f,.019f,Dark);
                    foreach (int side in new[]{-1,1})
                    {
                        var end = ShieldGrip + Y*(side*.09f);
                        Rod(end,end+Z*.07f,.023f,.031f,Steel);
                        var strap = Vector3.left*.095f + Y*(side*.079f);
                        Rod(strap-Z*.04f,strap-Z*.166f,.022f,.022f,Wood);
                        Rod(strap-Z*.166f,Vector3.left*.095f-Z*.19f,.022f,.022f,Wood);
                        Rod(strap-Z*.05f,strap-Z*.039f,.036f,.036f,Gold);
                    }
                    Rod(Z*.026f,Z*.076f,.303f,.16f,Dark,16);
                    Rod(Z*.076f,Z*.11f,.16f,.108f,Gold,12);
                    Rod(Z*.11f,Z*.159f,.1f,0,Steel);
                    for(int i=0;i<8;i++)
                    {
                        var p = Quaternion.AngleAxis(i*45,Z)*Y*.26f;
                        Rod(p+Z*.044f,p+Z*.068f,.016f,.01f,Gold);
                    }
                    break;
                case CombatProp.Bow:
                    Grip();
                    foreach(int s in new[]{-1,1})
                    {
                        Vector3 p=Y*.11f*s;
                        for(int i=1;i<=8;i++)
                        {
                            float t=i/8f;
                            Vector3 q=new(0,s*(.11f+.56f*t),-.24f*t*t);
                            Rod(p,q,.023f-.012f*t,.022f-.012f*t,i==8 ? Gold : Wood);
                            if (i==3 || i==7)
                                Rod(Vector3.Lerp(p,q,.75f),q,.021f,.021f,Gold);
                            p=q;
                        }
                    }
                    break;
                case CombatProp.Bowstring:
                    Rod(Vector3.zero,Y,.003f,.003f,Steel,4);
                    break;
                case CombatProp.Arrow:
                    Shaft(-.61f,.12f,.009f,Wood);
                    Rod(Y*.12f,Y*.24f,.036f,0,Steel,4);
                    Rod(-Y*.61f,-Y*.48f,.035f,.009f,Gold,4);
                    break;
                case CombatProp.Bolt:
                    Rod(-Y*.46f,Vector3.zero,0,.116f,new Color(1,.075f,.008f,1),7);
                    Rod(Vector3.zero,Y*.165f,.116f,0,Light,7);
                    for (int i=0;i<6;i++)
                    {
                        var p=Quaternion.AngleAxis(i*60,Y)*Z;
                        Rod(p*.09f,p*.19f-Y*(.32f+.08f*(i%2)),.044f,0,
                            i%2==0 ? Light : new Color(1,.14f,.005f,1),5);
                    }
                    break;
                case CombatProp.Ember:
                    Rod(-Y,Y,0,.48f,new Color(1,.065f,.005f,1),5);
                    Rod(Y,Y*1.5f,.48f,0,Light,5);
                    break;
                case CombatProp.Missile:
                    Rod(-Y*.36f,Y*.27f,.032f,.075f,new Color(.18f,.48f,1,1),7);
                    Rod(Y*.27f,Y*.58f,.075f,0,new Color(.72f,.92f,1,1),7);
                    Rod(-Y*.36f,-Y*.48f,.018f,.006f,Jade,5);
                    break;
                case CombatProp.GuidingBolt:
                    Rod(-Y*.48f,Y*.25f,.048f,.11f,new Color(1,.68f,.12f,1),7);
                    Rod(Y*.25f,Y*.72f,.11f,0,new Color(1,.97f,.72f,1),7);
                    for (int i = 0; i < 6; i++)
                    {
                        var axis = Quaternion.AngleAxis(i * 60, Y) * Z;
                        Rod(axis*.07f, axis*.25f + Y*.28f, .018f, .004f, Light, 5);
                    }
                    break;
                case CombatProp.NecroticWounds:
                    var voidColor = new Color(.16f,.025f,.24f,1);
                    var necroticColor = new Color(.58f,.08f,.78f,1);
                    var sicklyColor = new Color(.32f,.92f,.38f,1);
                    Rod(-Y*.24f,Y*.18f,.12f,.095f,voidColor,7);
                    Rod(Y*.18f,Y*.42f,.095f,0,necroticColor,6);
                    for (int s = -1; s <= 1; s++)
                    {
                        var root = new Vector3(s*.065f,.26f,0);
                        var claw = new Vector3(s*.18f,.47f + (s == 0 ? .04f : 0),s*.018f);
                        Rod(root,claw,.034f,.008f,necroticColor,5);
                        Rod(claw,claw + new Vector3(s*.055f,.16f,-s*.035f),.012f,0,sicklyColor,5);
                    }
                    break;
                case CombatProp.ChillTouch:
                    var spectralColor = new Color(.36f,.77f,1f,1);
                    var shadowColor = new Color(.11f,.14f,.42f,1);
                    Rod(-Y*.36f,Y*.18f,.08f,.1f,shadowColor,6);
                    Rod(Y*.18f,Y*.42f,.1f,0,spectralColor,6);
                    for (int s = -1; s <= 1; s++)
                    {
                        var root = new Vector3(s*.055f,.22f,0);
                        var finger = new Vector3(s*.15f,.44f + (s == 0 ? .06f : 0),s*.02f);
                        Rod(root,finger,.02f,.006f,spectralColor,5);
                        Rod(finger,finger + new Vector3(s*.045f,.14f,-s*.03f),.008f,0,shadowColor,5);
                    }
                    break;
                case CombatProp.RayOfFrost:
                    var iceColor = new Color(.52f,.9f,1f,1);
                    var glintColor = new Color(.88f,1f,1f,1);
                    Rod(-Y*.58f,Y*.46f,.026f,.06f,iceColor,6);
                    Rod(Y*.46f,Y*.82f,.06f,0,glintColor,6);
                    for (int i = 0; i < 6; i++)
                    {
                        var shard = Quaternion.AngleAxis(i * 60, Y) * Z;
                        Rod(shard*.07f,shard*.27f + Y*.34f,.012f,.003f,iceColor,5);
                    }
                    break;
                case CombatProp.FireBolt:
                    var flameColor = new Color(1f,.12f,.005f,1);
                    var flareColor = new Color(1f,.78f,.16f,1);
                    Rod(-Y*.58f,Y*.43f,.034f,.078f,flameColor,7);
                    Rod(Y*.43f,Y*.84f,.078f,0,flareColor,7);
                    for (int i = 0; i < 6; i++)
                    {
                        var flame = Quaternion.AngleAxis(i * 60, Y) * Z;
                        Rod(flame*.07f,flame*.24f - Y*.14f,.014f,0,flameColor,5);
                    }
                    break;
                case CombatProp.CureWounds:
                    var cureColor = new Color(.1f,1f,.58f,1);
                    var cureGold = new Color(.9f,1f,.48f,1);
                    Rod(-Y*.28f,Y*.28f,.055f,.085f,cureColor,7);
                    Rod(-Z*.2f,Z*.2f,.055f,.055f,cureGold,7);
                    Rod(-Y*.05f,Y*.45f,.018f,0,cureGold,5);
                    break;
                case CombatProp.HealingWord:
                    var wordColor = new Color(1f,.58f,.88f,1);
                    var wordGlow = new Color(1f,.92f,.58f,1);
                    Rod(-Y*.24f,Y*.18f,.045f,.075f,wordColor,7);
                    Rod(Y*.18f,Y*.43f,.075f,0,wordGlow,7);
                    Rod(new(-.16f,.08f,0),new(.16f,.08f,0),.018f,.01f,wordGlow,5);
                    Rod(new(-.1f,.02f,0),new(.1f,-.08f,0),.012f,0,wordColor,5);
                    break;
                case CombatProp.SpareTheDying:
                    var calmColor = new Color(.28f,1f,.78f,1);
                    var calmGold = new Color(.9f,1f,.72f,1);
                    Rod(-Y*.16f,Y*.26f,.04f,.07f,calmColor,7);
                    for (int i = 0; i < 8; i++)
                    {
                        var ray = Quaternion.AngleAxis(i * 45, Y) * Z;
                        Rod(ray*.05f,ray*.27f + Y*.18f,.012f,0,i % 2 == 0 ? calmColor : calmGold,5);
                    }
                    break;
                case CombatProp.PotionOfHealing:
                    var potionGlass = new Color(.18f,.9f,.72f,1);
                    var potionLiquid = new Color(.95f,1f,.34f,1);
                    var potionCork = new Color(.35f,.16f,.06f,1);
                    Rod(-Y*.3f,Y*.08f,.14f,.14f,potionGlass,8);
                    Rod(-Y*.12f,Y*.12f,.105f,.105f,potionLiquid,8);
                    Rod(Y*.08f,Y*.28f,.062f,.062f,potionGlass,7);
                    Rod(Y*.28f,Y*.4f,.06f,0,potionCork,6);
                    break;
                case CombatProp.Spark:
                    Rod(-Y,Y,0,.36f,Light,5);
                    Rod(Y,Y*1.5f,.36f,0,Light,5);
                    break;
                case CombatProp.Ring:
                case CombatProp.Slash:
                    bool ring = prop == CombatProp.Ring;
                    for (int i=0;i<48;i++)
                    {
                        Vector3 Point(int j) => Quaternion.AngleAxis(j*(ring ? 7.5f : 3.5f),Y)*Z;
                        float Width(int j) => ring ? .025f : .13f*Mathf.Sin(Mathf.PI*j/48);
                        var a=Point(i); var b=Point(i+1);
                        var c=a*(1-Width(i)); var d=b*(1-Width(i+1));
                        var color=ring ? Jade : Light;
                        Face(a,b,c,color); Face(b,d,c,color);
                    }
                    break;
            }
        }
    }
}
