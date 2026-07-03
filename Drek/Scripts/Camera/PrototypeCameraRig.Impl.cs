using Godot;

/// 原型自由飛行相機的具體實現。
public partial class PrototypeCameraRig {
	/// 初始化相機引用並默認抓取鼠標。
	public override partial void _Ready() {
		Camera = GetNode<Camera3D>("Camera3D");
		PitchDeg = Camera.RotationDegrees.X;
		Input.MouseMode = Input.MouseModeEnum.Captured;
	}

	/// 處理鼠標抓取/釋放與鼠標視角旋轉。
	public override partial void _UnhandledInput(InputEvent Event) {
		// step 1: 允許玩家用 Esc 釋放鼠標，方便切回編輯或操作窗口。
		if(Event.IsActionPressed("ui_cancel")) {
			Input.MouseMode = Input.MouseModeEnum.Visible;
			return;
		}

		// step 2: 左鍵重新抓取鼠標，恢復第一人稱/飛行視角控制。
		if(Event is InputEventMouseButton MouseButtonEvent
			&& MouseButtonEvent.Pressed
			&& MouseButtonEvent.ButtonIndex == MouseButton.Left) {
			Input.MouseMode = Input.MouseModeEnum.Captured;
			return;
		}

		// step 3: 只有在鼠標被抓取時才響應移動事件，避免 UI 狀態下視角亂轉。
		if(Input.MouseMode != Input.MouseModeEnum.Captured) {
			return;
		}

		// step 4: 水平旋轉作用在相機架本身；垂直旋轉只作用在子相機。
		if(Event is not InputEventMouseMotion MouseMotionEvent) {
			return;
		}

		RotateY(Mathf.DegToRad(-MouseMotionEvent.Relative.X * YawSensitivityDeg));

		PitchDeg -= MouseMotionEvent.Relative.Y * PitchSensitivityDeg;
		PitchDeg = Mathf.Clamp(PitchDeg, -MaxPitchDeg, MaxPitchDeg);

		if(Camera is not null) {
			var Rotation = Camera.RotationDegrees;
			Rotation.X = PitchDeg;
			Camera.RotationDegrees = Rotation;
		}
	}

	/// 根據鍵盤輸入移動相機架，提供類似創造模式的自由飛行。
	public override partial void _Process(double Delta) {
		// step 1: 鼠標未抓取時停止飛行移動，避免窗口外誤觸造成場景亂飄。
		if(Input.MouseMode != Input.MouseModeEnum.Captured) {
			return;
		}

		// step 2: 聚合鍵盤輸入，構造本地空間中的移動方向。
		Vector3 LocalDirection = Vector3.Zero;

		if(Input.IsPhysicalKeyPressed(Key.W)) {
			LocalDirection.Z -= 1.0f;
		}
		if(Input.IsPhysicalKeyPressed(Key.S)) {
			LocalDirection.Z += 1.0f;
		}
		if(Input.IsPhysicalKeyPressed(Key.A)) {
			LocalDirection.X -= 1.0f;
		}
		if(Input.IsPhysicalKeyPressed(Key.D)) {
			LocalDirection.X += 1.0f;
		}
		if(Input.IsPhysicalKeyPressed(Key.Space)) {
			LocalDirection.Y += 1.0f;
		}
		if(Input.IsPhysicalKeyPressed(Key.Shift)) {
			LocalDirection.Y -= 1.0f;
		}

		if(LocalDirection == Vector3.Zero) {
			return;
		}

		LocalDirection = LocalDirection.Normalized();

		// step 3: 支持按住 Ctrl 衝刺，加快長距離巡場速度。
		var CurrentSpeed = MoveSpeed;
		if(Input.IsPhysicalKeyPressed(Key.Ctrl)) {
			CurrentSpeed *= FastMoveMultiplier;
		}

		// step 4: 使用節點自身基向量換算到世界位移，保證前後左右與視角一致。
		var WorldDirection
			= (-GlobalBasis.Z * LocalDirection.Z)
			+ (GlobalBasis.X * LocalDirection.X)
			+ (Vector3.Up * LocalDirection.Y);

		GlobalPosition += WorldDirection * CurrentSpeed * (float)Delta;
	}
}
