using Godot;

/// 角色原型。
/// 目前只承擔最小責任：作為可被點選的目標，並在選中時顯示高亮。
public partial class PlayerPawn : CharacterBody3D {
	/// 未選中狀態使用的顏色。
	private static readonly Color IdleColor = new(0.78f, 0.78f, 0.82f, 1.0f);

	/// 被選中狀態使用的顏色。
	private static readonly Color SelectedColor = new(1.0f, 0.78f, 0.26f, 1.0f);

	/// 可見模型節點。
	private MeshInstance3D Mesh = null!;

	/// 動態創建並持有的材質，之後只改它的顏色，不反覆 new。
	private StandardMaterial3D Material = null!;

	/// 初始化模型引用與可切換的材質。
	public override partial void _Ready();

	/// 切換角色的選中高亮狀態。
	public partial void SetSelected(bool IsSelected);
}
