using GameCore.UI.InGame.Services;
using UnityEngine;
using UnityEngine.UIElements;

namespace GameCore.UI.InGame
{
    /// <summary>Each result reveals its own recorded dice without requesting another roll.</summary>
    public static class DiceResultView
    {
        public static VisualElement Build(DiceResultPart[] rolls)
        {
            var group = new VisualElement();
            foreach (var roll in rolls) group.Add(Result(roll));
            return group;
        }

        public static VisualElement DieIcon(int sides)
        {
            var icon = new VisualElement { pickingMode = PickingMode.Ignore };
            icon.AddToClassList("roll-die");
            icon.generateVisualContent += ctx => DrawDie(ctx.painter2D, icon.contentRect, icon.resolvedStyle.color, sides);
            return icon;
        }

        private static VisualElement Result(DiceResultPart roll)
        {
            var result = new VisualElement();
            var row = new Button
            {
                name = roll.Kind switch
                {
                    DiceResultKind.Attack => "hit-result",
                    DiceResultKind.Damage => "damage-result",
                    _ => "check-result"
                },
                tooltip = roll.Kind == DiceResultKind.Damage ? "Damage on hit · Show dice" : "Show dice"
            };
            row.AddToClassList("dice-result");
            row.AddToClassList(row.name);
            row.Add(DieIcon(roll.DieType));
            var caption = new VisualElement { pickingMode = PickingMode.Ignore };
            caption.AddToClassList("roll-caption");
            caption.Add(Text(roll.Label, "roll-label"));
            var formula = Text(roll.Formula, "roll-formula");
            caption.Add(formula);
            row.Add(caption);
            row.Add(Text(roll.Total.ToString(), "roll-total"));
            result.Add(row);

            // Keep the links outside the result button so inspecting a number never closes the row.
            var math = new VisualElement();
            math.AddToClassList("roll-math");
            result.Add(math);
            var source = Text("", "roll-source");
            source.name = "roll-source";
            Button selected = null;
            for (int i = 0; i < roll.Terms.Count; i++)
            {
                var term = roll.Terms[i];
                if (i > 0) math.Add(Text(term.Value < 0 ? "−" : "+", "roll-operator"));
                var link = new Button
                {
                    name = "roll-term-" + i,
                    text = i == 0 ? term.Value.ToString() : System.Math.Abs((long)term.Value).ToString(),
                    tooltip = term.Source
                };
                link.AddToClassList("roll-term");
                math.Add(link);
                link.clicked += () =>
                {
                    selected?.RemoveFromClassList("selected");
                    selected = link;
                    selected.AddToClassList("selected");
                    source.text = SourceName(term.Source);
                };
            }
            math.Add(source);

            void Expand(bool show)
            {
                formula.style.display = math.style.display = show ? DisplayStyle.Flex : DisplayStyle.None;
                selected?.RemoveFromClassList("selected");
                selected = null;
                source.text = string.Empty;
            }
            Expand(false);
            row.clicked += () =>
            {
                bool show = math.style.display.value == DisplayStyle.None;
                Expand(show);
                if (show) math.schedule.Execute(() => math.GetFirstAncestorOfType<ScrollView>()?.ScrollTo(math));
            };
            return result;
        }

        private static string SourceName(string source) => source switch
        {
            "STR" => "Strength",
            "DEX" => "Dexterity",
            "CON" => "Constitution",
            "INT" => "Intelligence",
            "WIS" => "Wisdom",
            "CHA" => "Charisma",
            _ => source
        };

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
