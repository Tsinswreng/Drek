using Godot;

/// 原型主場景的具體實現。
public partial class Main {
	/// 初始化場景內節點引用。
	public override partial void _Ready() {
		Camera = GetNode<Camera3D>("PrototypeCameraRig/Camera3D");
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

		if(SelectedPawn is not null) {
			SelectedPawn.SetSelected(true);
		}
	}
}
