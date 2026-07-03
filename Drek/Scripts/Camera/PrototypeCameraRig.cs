using Godot;

/// 原型自由飛行相機。
/// 目標是先提供類似 MC 創造模式的場景漫遊能力，
/// 方便後續調地圖、角色尺寸與戰鬥視角。
public partial class PrototypeCameraRig : Node3D {
	/// 水平方向鼠標靈敏度，單位為度/像素。
	private const float YawSensitivityDeg = 0.12f;

	/// 垂直方向鼠標靈敏度，單位為度/像素。
	private const float PitchSensitivityDeg = 0.12f;

	/// 基礎飛行速度，單位為米/秒。
	private const float MoveSpeed = 8.0f;

	/// 衝刺速度倍率。
	private const float FastMoveMultiplier = 2.5f;

	/// 防止視角翻轉的俯仰角限制。
	private const float MaxPitchDeg = 89.0f;

	/// 子相機節點。
	private Camera3D Camera = null!;

	/// 當前累積的俯仰角。
	private float PitchDeg = 0.0f;

	/// 初始化相機引用並默認抓取鼠標。
	public override partial void _Ready();
	
	/// 處理鼠標抓取/釋放與鼠標視角旋轉。
	public override partial void _UnhandledInput(InputEvent Event);

	/// 根據鍵盤輸入移動相機架，提供類似創造模式的自由飛行。
	public override partial void _Process(double Delta);
}
