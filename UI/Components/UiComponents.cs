namespace Game.UI.Components;
public sealed record GlassPanelStyle(float Opacity=.72f,float BlurRadius=18f,float CornerRadius=18f,float BorderOpacity=.18f);
public sealed record ConfirmationDialogModel(string TitleKey,string MessageKey,string ConfirmKey,string CancelKey);
public sealed record ProgressBarState { public float Value {get;} public float Max {get;} public string Semantic {get;} public ProgressBarState(float value,float max,string semantic){if(max<=0||value<0||value>max)throw new ArgumentOutOfRangeException();Value=value;Max=max;Semantic=semantic??throw new ArgumentNullException(nameof(semantic));} }
public sealed record UiButtonState(string Id,string LabelKey,bool Enabled=true,bool Selected=false);
