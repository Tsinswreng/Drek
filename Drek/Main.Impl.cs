using Godot;

/// 原型主場景的具體實現。
public partial class Main {
	/// 初始化場景內節點引用。
	public override partial void _Ready() {
		Camera = GetNode<Camera3D>("PrototypeCameraRig/Camera3D");
		PawnActionPanel = GetNode<Control>("CanvasLayer/PawnActionPanel");
		ClosePawnActionButton = GetNode<Button>("CanvasLayer/PawnActionPanel/MarginContainer/VBoxContainer/HeaderHBox/ClosePawnActionButton");
		MovePawnButton = GetNode<Button>("CanvasLayer/PawnActionPanel/MarginContainer/VBoxContainer/MovePawnButton");

		// step 1: 綁定 UI 事件；面板行為先全部由 Main 統一管理。
		ClosePawnActionButton.Pressed += OnClosePawnActionButtonPressed;
		MovePawnButton.Pressed += OnMovePawnButtonPressed;

		// step 2: 啟動時沒有選中角色，操作面板必須隱藏。
		PawnActionPanel.Visible = false;
		GD.Print("Drek started.");
	}

	/// 處理場景級輸入，例如角色點選。
	public override partial void _UnhandledInput(InputEvent Event) {
		// step 1: 只在鼠標可見時處理左鍵點選，避免和自由飛行視角搶輸入。
		if(Input.MouseMode != Input.MouseModeEnum.Visible) {
			return;
		}

		if(Event is not InputEventMouseButton MouseButtonEvent) {
			return;
		}

		if(!MouseButtonEvent.Pressed || MouseButtonEvent.ButtonIndex != MouseButton.Left) {
			return;
		}

		// step 2: 用當前相機把屏幕位置投影成射線，再在物理世界中做拾取。
		var RayOrigin = Camera.ProjectRayOrigin(MouseButtonEvent.Position);
		var RayDirection = Camera.ProjectRayNormal(MouseButtonEvent.Position);
		var Query = PhysicsRayQueryParameters3D.Create(RayOrigin, RayOrigin + RayDirection * 512.0f);
		var Hit = GetWorld3D().DirectSpaceState.IntersectRay(Query);

		// step 3: 命中角色則切換選中；點到空白則清空選中。
		if(Hit.Count == 0) {
			SetSelectedPawn(null);
			return;
		}

		if(!Hit.TryGetValue("collider", out var ColliderValue)) {
			SetSelectedPawn(null);
			return;
		}

		var Pawn = ColliderValue.AsGodotObject() as PlayerPawn;
		SetSelectedPawn(Pawn);
	}

	/// 切換當前選中角色，並同步更新高亮狀態。
	private void SetSelectedPawn(PlayerPawn Pawn) {
		// step 1: 若選中的還是同一個角色，不重複做高亮切換。
		if(SelectedPawn == Pawn) {
			return;
		}

		// step 2: 先清除上一個角色的選中態，再設置新的選中態。
		if(SelectedPawn is not null) {
			SelectedPawn.SetSelected(false);
		}

		SelectedPawn = Pawn;
		IsMoveModeActive = false;

		// step 3: 若有選中角色，則高亮並顯示操作面板；否則隱藏面板。
		if(SelectedPawn is not null) {
			SelectedPawn.SetSelected(true);
			PawnActionPanel.Visible = true;
			MovePawnButton.Text = "移動";
			return;
		}

		PawnActionPanel.Visible = false;
		MovePawnButton.Text = "移動";
	}

	/// 關閉角色操作面板。
	/// 目前“關閉”直接視為取消選中，避免角色高亮留在場上但 UI 消失。
	private void OnClosePawnActionButtonPressed() {
		SetSelectedPawn(null);
	}

	/// 進入角色移動模式。
	/// 這一版先只切狀態，不真正執行位移；下一步再接移動瞄準。
	private void OnMovePawnButtonPressed() {
		if(SelectedPawn is null) {
			return;
		}

		IsMoveModeActive = true;
		MovePawnButton.Text = "移動中";
	}
}
