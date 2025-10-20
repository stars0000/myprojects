using Microsoft.Maui.Controls;

namespace Quizapp
{
    public class ScaleAction : TriggerAction<VisualElement>
    {
        public double Scale { get; set; }

        protected override void Invoke(VisualElement sender)
        {
            sender.ScaleTo(Scale, 100, Easing.SinInOut);
        }
    }
}