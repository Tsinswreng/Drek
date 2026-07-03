using Godot;

/// 原型主場景。
/// 目前只負責最小的場景級交互：管理當前選中的角色，並處理鼠標點選。
public partial class Main : Node3D {
	/// 當前主相機，用於把屏幕點擊轉成 3D 射線。
	private Camera3D Camera = null!;

	/// 當前被選中的角色；允許為空，表示沒有選中任何角色。
	private PlayerPawn SelectedPawn = null!;

	/// 初始化場景內節點引用。
	public override partial void _Ready();

	/// 處理場景級輸入，例如角色點選。
	public override partial void _UnhandledInput(InputEvent Event);
}
