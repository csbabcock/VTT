using System;
using GameCore.PlayerData;
using UnityEngine.UIElements;

namespace GameCore.UI.InGame
{
    /// <summary>One resource card shared by Overview and Features.</summary>
    public sealed class FeaturePoolView : VisualElement
    {
        public FeaturePoolView(FeaturePool pool, int spent, bool canSpend, bool dm,
            Action<LimitedFeature, bool, int> request)
        {
            name = $"pool-{pool.Id}";
            AddToClassList("enc-card");
            AddToClassList("feature-pool");
            int remaining = Math.Max(0, pool.Maximum - spent);
            bool points = pool.Id == LimitedFeature.LayOnHands;
            var header = new VisualElement();
            header.AddToClassList("feature-header");
            var title = new Label(pool.Name);
            title.AddToClassList("feature-title");
            header.Add(title);
            var balance = new Label($"{remaining} / {pool.Maximum}") { name = "balance" };
            balance.AddToClassList("feature-balance");
            header.Add(balance);
            Add(header);

            if (points)
            {
                var track = new VisualElement();
                track.AddToClassList("feature-track");
                var fill = new VisualElement();
                fill.AddToClassList("feature-fill");
                fill.style.width = Length.Percent(pool.Maximum > 0 ? 100f * remaining / pool.Maximum : 0);
                track.Add(fill);
                Add(track);
            }

            var controls = new VisualElement();
            controls.AddToClassList("feature-controls");
            var rest = new Label(pool.ShortRest ? "Short or long rest" : "Long rest");
            rest.AddToClassList("feature-detail");
            if (points) Add(rest);
            else controls.Add(rest);

            IntegerField amount = null;
            if (points)
            {
                amount = new IntegerField("Points") { name = "points", value = 1 };
                amount.AddToClassList("enc-number");
                amount.AddToClassList("enc-help");
                amount.tooltip = "Tab to an available action. Escape leaves the field.";
                amount.SetEnabled((canSpend && remaining > 0) || (dm && spent > 0));
                controls.Add(amount);
            }

            Button CreateButton(bool restore, string caption)
            {
                var button = new Button(() => request?.Invoke(pool.Id, restore, amount?.value ?? 1))
                {
                    name = restore ? "refund" : "spend", text = caption
                };
                button.AddToClassList("enc-button");
                button.AddToClassList("enc-help");
                if (!restore) button.AddToClassList("enc-primary");
                controls.Add(button);
                return button;
            }

            bool endurance = pool.Id == LimitedFeature.RelentlessEndurance;
            var spend = CreateButton(false, endurance ? "Stay at 1 HP" : "Use");
            var refund = dm ? CreateButton(true, "Refund") : null;
            Add(controls);

            var hint = new Label { name = "amount-hint" };
            hint.AddToClassList("feature-hint");
            if (points) Add(hint);

            void Refresh(int count)
            {
                string reason = count < 1 ? "Enter at least 1." :
                    endurance && !canSpend ? "Available when damage drops you to 0 HP without killing you." :
                    !canSpend ? "Spending unavailable this turn or while incapacitated." :
                    count > remaining ? $"Only {remaining} remaining." : "";
                spend.SetEnabled(reason.Length == 0);
                spend.tooltip = reason.Length > 0 ? reason : endurance ? "Spend this use to stay at 1 HP." :
                    "Record a use. Resolve the effect with the DM.";
                if (refund != null)
                {
                    refund.SetEnabled(count > 0 && count <= spent);
                    refund.tooltip = count > spent ? $"Only {spent} spent." : "Restore recorded uses.";
                }
                hint.text = reason.Length > 0 && refund?.enabledSelf != true ? reason : "";
                hint.style.display = hint.text.Length == 0 ? DisplayStyle.None : DisplayStyle.Flex;
            }

            if (amount != null)
            {
                amount.RegisterValueChangedCallback(evt => Refresh(evt.newValue));
                amount.RegisterCallback<KeyDownEvent>(evt =>
                {
                    if (evt.keyCode == UnityEngine.KeyCode.Escape)
                        amount.Blur();
                    else if (evt.keyCode == UnityEngine.KeyCode.Tab && !evt.shiftKey)
                    {
                        var next = spend.enabledInHierarchy ? spend : refund;
                        if (next == null || !next.enabledInHierarchy) return;
                        next.Focus();
                    }
                    else return;
                    evt.StopImmediatePropagation();
                }, TrickleDown.TrickleDown);
            }
            Refresh(1);
        }
    }
}
