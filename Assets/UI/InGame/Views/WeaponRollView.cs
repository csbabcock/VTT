using GameCore.UI.InGame.Services;
using UnityEngine;
using UnityEngine.UIElements;

namespace GameCore.UI.InGame
{
    /// <summary>Each result reveals its own recorded dice without requesting another roll.</summary>
    public static class WeaponRollView
    {
        public static VisualElement Build(WeaponRollPart[] rolls)
        {
            var group = new VisualElement();
            for (int i = 0; i < rolls.Length; i++)
                group.Add(Result(rolls[i], i == 0));
            return group;
        }

        private static Button Result(WeaponRollPart roll, bool attack)
        {
            var row = new Button
            {
                name = attack ? "hit-result" : "damage-result",
                tooltip = attack ? "Show attack dice" : "Damage on hit · Show dice"
            };
            row.AddToClassList("weapon-result");
            row.AddToClassList(attack ? "hit-result" : "damage-result");
            var icon = new VisualElement { pickingMode = PickingMode.Ignore };
            icon.AddToClassList("roll-die");
            icon.generateVisualContent += ctx => DrawDie(ctx.painter2D, icon.contentRect, icon.resolvedStyle.color, roll.DieType);
            row.Add(icon);
            var caption = new VisualElement { pickingMode = PickingMode.Ignore };
            caption.AddToClassList("roll-caption");
            caption.Add(Text(roll.Label, "roll-label"));
            var formula = Text(roll.Formula, "roll-formula");
            caption.Add(formula);
            row.Add(caption);
            var math = Text(roll.Breakdown + "  =", "roll-math");
            row.Add(math);
            row.Add(Text(roll.Total.ToString(), "roll-total"));
            var indicator = Text("+", "roll-indicator");
            row.Add(indicator);

            void Expand(bool show)
            {
                formula.style.display = math.style.display = show ? DisplayStyle.Flex : DisplayStyle.None;
                indicator.text = show ? "−" : "+";
                row.EnableInClassList("expanded", show);
            }
            Expand(false);
            row.clicked += () =>
            {
                bool show = !row.ClassListContains("expanded");
                Expand(show);
                if (show) row.schedule.Execute(() => row.GetFirstAncestorOfType<ScrollView>()?.ScrollTo(row));
            };
            return row;
        }

        private static Label Text(string text, string style)
        {
            var label = new Label(text) { pickingMode = PickingMode.Ignore, enableRichText = false };
            label.AddToClassList(style);
            return label;
        }

        private static void DrawDie(Painter2D pen, Rect rect, Color color, int sides)
        {
            if (rect.width < 2 || rect.height < 2) return;
            var radius = Mathf.Min(rect.width, rect.height) * 0.44f;
            Vector2 Point(float x, float y) => rect.center + new Vector2(x, y) * radius;
            pen.strokeColor = color;
            pen.lineWidth = 1.5f;
            pen.BeginPath();
            pen.MoveTo(Point(0, -1));
            if (sides == 8)
            {
                pen.LineTo(Point(1, 0));
                pen.LineTo(Point(0, 1));
                pen.LineTo(Point(-1, 0));
                pen.ClosePath();
                pen.MoveTo(Point(-1, 0));
                pen.LineTo(Point(0, 0.36f));
                pen.LineTo(Point(1, 0));
                pen.MoveTo(Point(0, 0.36f));
                pen.LineTo(Point(0, -1));
            }
            else
            {
                pen.LineTo(Point(.87f, -.5f));
                pen.LineTo(Point(.87f, .5f));
                pen.LineTo(Point(0, 1));
                pen.LineTo(Point(-.87f, .5f));
                pen.LineTo(Point(-.87f, -.5f));
                pen.ClosePath();
                if (sides == 6)
                {
                    pen.MoveTo(Point(-.87f, -.5f));
                    pen.LineTo(rect.center);
                    pen.LineTo(Point(.87f, -.5f));
                    pen.MoveTo(rect.center);
                    pen.LineTo(Point(0, 1));
                }
                else
                {
                    pen.MoveTo(Point(0, -1));
                    pen.LineTo(Point(.87f, .5f));
                    pen.LineTo(Point(-.87f, .5f));
                    pen.ClosePath();
                }
            }
            pen.Stroke();
        }
    }
}
