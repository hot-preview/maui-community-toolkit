using CommunityToolkit.Maui.Animations;
using CommunityToolkit.Maui.PreviewTests.ViewModels.Behaviors;

namespace CommunityToolkit.Maui.PreviewTests.Pages.Behaviors;

public partial class AnimationBehaviorPage : BasePage<AnimationBehaviorViewModel>
{
	public AnimationBehaviorPage(AnimationBehaviorViewModel animationBehaviorViewModel) : base(animationBehaviorViewModel)
	{
		InitializeComponent();
	}
}

partial class SampleScaleAnimation : BaseAnimation
{
	public override async Task Animate(VisualElement view, CancellationToken token)
	{
		await view.ScaleTo(1.2, Length, Easing).WaitAsync(token);
		await view.ScaleTo(1, Length, Easing).WaitAsync(token);
	}
}

partial class SampleScaleToAnimation : BaseAnimation
{
	public double Scale { get; set; }

	public override Task Animate(VisualElement view, CancellationToken token)
		=> view.ScaleTo(Scale, Length, Easing).WaitAsync(token);
}