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
        private static readonly Color Iron = new(.16f,.18f,.20f,0);
        private static readonly Color Steel = new(.55f,.59f,.62f,0);
        private static readonly Color Dark = new(.078f,.046f,.028f,0);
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

        private void Rod(Vector3 a, Vector3 b, float r, float end, Color color, int sides = 8, float depth = 1f)
        {
            var axis = (b-a).normalized;
            var u = Vector3.Cross(axis, Mathf.Abs(axis.z) > .9f ? Y : Z).normalized;
            var v = Vector3.Cross(axis,u) * depth;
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

        // Metres on the 1.76 m player. Animation samples these same local points.
        internal static readonly Vector3 SwordTip = Y * .86f;
        internal static readonly Vector3 AxeEdge = new(.155f, .46f, 0);
        internal const float StaffTip = .88f;
        internal const float WandTip = .30f;
        internal const float BowHalfHeight = .67f;
        internal const float BowDepth = .24f;
        internal const float NockOffset = .61f;

        private void Shape(CombatProp prop)
        {
            switch (prop)
            {
                case CombatProp.Sword:
                    Rod(-Y*.095f, Y*.08f, .017f, .017f, Dark, 6);
                    Rod(-Y*.12f, -Y*.093f, .023f, .028f, Steel, 6);
                    Rod(new(-.105f,.08f,0), new(.105f,.08f,0), .018f, .018f, Iron, 4);
                    // Diamond section with the cutting edges along local X.
                    Rod(Y*.09f, Y*.76f, .029f, .019f, Steel, 4, .25f);
                    Rod(Y*.76f, SwordTip, .019f, 0, Steel, 4, .25f);
                    break;
                case CombatProp.Axe:
                    Rod(-Y*.17f, Y*.50f, .018f, .016f, Wood, 6);
                    Rod(new(-.045f,.46f,0), new(.035f,.46f,0), .04f, .04f, Iron, 6, .65f);
                    Rod(new(.02f,.46f,0), new(.135f,.46f,0), .035f, .087f, Iron, 6, .16f);
                    Rod(new(.135f,.46f,0), AxeEdge, .087f, .089f, Steel, 6, .10f);
                    break;
                case CombatProp.Hammer:
                    Rod(-Y*.16f, Y*.46f, .018f, .016f, Wood, 6);
                    Rod(new(-.10f,.445f,0), new(.09f,.445f,0), .055f, .055f, Iron, 4);
                    Rod(new(.085f,.445f,0), new(.115f,.445f,0), .055f, .062f, Steel, 4);
                    break;
                case CombatProp.Trident:
                    Rod(-Y*.60f, Y*.88f, .017f, .015f, Wood, 6);
                    Rod(new(-.082f,.88f,0), new(.082f,.88f,0), .016f, .016f, Iron, 4);
                    for (int s = -1; s <= 1; s++)
                    {
                        var root = new Vector3(s*.075f, .88f, 0);
                        Rod(root, root + Y*(s == 0 ? .25f : .20f), .014f, 0, Steel, 4);
                    }
                    break;
                case CombatProp.Wand:
                    Rod(-Y*.075f, Y*.055f, .015f, .013f, Dark, 6);
                    Rod(Y*.055f, Y*WandTip, .013f, .004f, Wood, 6);
                    break;
                case CombatProp.Staff:
                    Rod(-Y*.78f, Y*.81f, .017f, .021f, Wood, 6);
                    Rod(Y*.81f, Y*StaffTip, .024f, .021f, Iron, 6);
                    break;
                case CombatProp.Shield:
                    Rod(-Z*.032f, Z*.005f, .285f, .285f, Iron, 12);
                    Rod(Z*.005f, Z*.015f, .26f, .26f, Wood, 12);
                    Rod(Z*.015f, Z*.066f, .087f, .045f, Steel, 8);
                    Rod(ShieldGrip-Y*.08f, ShieldGrip+Y*.08f, .017f, .017f, Dark, 6);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        var end = ShieldGrip + Y*(side*.08f);
                        Rod(end, end+Z*.08f, .018f, .018f, Iron, 4);
                        var strap = Vector3.left*.095f + Y*(side*.08f);
                        Rod(strap-Z*.03f, strap-Z*.16f, .016f, .016f, Dark, 4);
                    }
                    Rod(new(-.095f,-.08f,-.16f), new(-.095f,.08f,-.16f), .016f, .016f, Dark, 4);
                    break;
                case CombatProp.Bow:
                    Rod(-Y*.09f, Y*.09f, .018f, .018f, Dark, 6);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        var bend = new Vector3(0, side*.36f, -.045f);
                        var shoulder = new Vector3(0, side*.55f, -.13f);
                        var tip = new Vector3(0, side*BowHalfHeight, -BowDepth);
                        Rod(Y*(side*.085f), bend, .017f, .015f, Wood, 5);
                        Rod(bend, shoulder, .015f, .012f, Wood, 5);
                        Rod(shoulder, tip, .012f, .007f, Wood, 5);
                    }
                    break;
                case CombatProp.Bowstring:
                    Rod(Vector3.zero,Y,.003f,.003f,Steel,4);
                    break;
                case CombatProp.Arrow:
                    Rod(-Y*NockOffset, Y*.12f, .005f, .005f, Wood, 5);
                    Rod(Y*.12f, Y*.18f, .016f, 0, Steel, 4, .4f);
                    Rod(-Y*.59f, -Y*.50f, .017f, .005f, Iron, 4, .3f);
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
