using UnityEngine;
using UnityEngine.InputSystem;
#region 플레이어 이동 스크립트
/*
 ● 플레이어 이동 스크립트 ●
 - Horizontal, Vertical 기반으로 움직이게 테스트로 작업 -> 추후 뉴인풋 도입후 수정예정
 - 테스트로 이동속도를 변경하도록 작업 -> 프토토타입에서 자세에따른 이동속도 변경이 추가될 예정
 - 추후 이동속도는 플레이어 데이터 라는 항목에서 제어할 예정
 */
#endregion

public class P_Move_Test : MonoBehaviour
{
    [SerializeField] private Transform _playerTr;
    [SerializeField, Range(0.1f, 15.0f)] private float _mSpeed = 10;

    private void Awake()
    {
        if (_playerTr == null && CompareTag("Player"))
        {
            _playerTr = transform;
        }
    }

    private Vector2 Move_Input()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) { return Vector2.zero; }

        float inputX = 0f;
        float inputY = 0f;

        if (kb.aKey.isPressed) { inputX -= 1f; }
        if (kb.dKey.isPressed) { inputX += 1f; }
        if (kb.sKey.isPressed) { inputY -= 1f; }
        if (kb.wKey.isPressed) { inputY += 1f; }

        return Vector2.ClampMagnitude(new Vector2(inputX, inputY), 1f);
    }

    private void Update()
    {
#if UNITY_EDITOR
        TestSpeedUpdate();
#endif
        Move(Move_Input());
    }

    private void Move(Vector2 input)
    {
        if (_playerTr == null) { return; }

        Vector2 moveInput = input;
        float moveX = input.x;
        float moveY = input.y;
        float t = 1.0f - Mathf.Exp(-_mSpeed * Time.deltaTime);

        Vector2 startPos = _playerTr.position;
        Vector2 movePos = new Vector2(startPos.x + moveX, startPos.y + moveY);
        Vector2 endPos = Vector3.Lerp(startPos, movePos, t);

        _playerTr.position = endPos;
    }
#if UNITY_EDITOR
    private void TestSpeedUpdate()
    {
        bool speedUpKey = Keyboard.current.pKey.wasPressedThisFrame;
        bool speedDownKey = Keyboard.current.oKey.wasPressedThisFrame;

        if (speedUpKey || speedDownKey)
        {
            _mSpeed = speedUpKey ? _mSpeed += 0.5f : speedDownKey ? _mSpeed -= 0.5f : _mSpeed;
            _mSpeed = Mathf.Clamp(_mSpeed, 0.1f, 15f);
            Debug.LogWarning($"[{this}] : 이동속도 업데이트 : [{_mSpeed}]");
        }
    }
#endif
}
