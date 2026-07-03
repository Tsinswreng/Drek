using Godot;

/// 角色原型的具體實現。
public partial class PlayerPawn {
	/// 初始化模型引用與可切換的材質。
	public override partial void _Ready() {
		Mesh = GetNode<MeshInstance3D>("MeshInstance3D");
		Material = new StandardMaterial3D();
		Material.AlbedoColor = IdleColor;
		Material.Roughness = 0.85f;
		Mesh.MaterialOverride = Material;
	}

	/// 切換角色的選中高亮狀態。
	public partial void SetSelected(bool IsSelected) {
		// 只改材質顏色，先用最低成本把“被選中”這個信息做出來。
		Material.AlbedoColor = IsSelected ? SelectedColor : IdleColor;
	}
}
