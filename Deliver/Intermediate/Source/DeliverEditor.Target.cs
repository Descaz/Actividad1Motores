using UnrealBuildTool;

public class DeliverEditorTarget : TargetRules
{
	public DeliverEditorTarget(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Editor;
		ExtraModuleNames.Add("Deliver");
	}
}
