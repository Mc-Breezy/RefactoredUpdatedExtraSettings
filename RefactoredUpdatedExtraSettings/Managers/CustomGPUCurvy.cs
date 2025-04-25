using Agents;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using Enemies;
using Player;
using RefactoredUpdatedExtraSettings.Modules.EnvironmentHazards.TentacleTrap;
using SNetwork;
using System.Collections;
using UnityEngine;

#nullable disable
namespace RefactoredUpdatedExtraSettings.Managers
{
    public class CustomGPUCurvy : MonoBehaviour
    {
        public GPUCurvy GPUCurvy;
        public CellSoundPlayer Sound;
        private Transform _sourceAlign;
        private GPUCurvyType _GPUCurvyType;
        private bool _retractOnTentacleCollision = true;
        private bool _collisionCheck = true;
        private int _splineLength;
        private int _attackSplineStartIndex;
        private GPUC_ControlPoint[] _lastAttackSpline;
        private float _minLengthWhenIn;
        private float _splineWidthScaleMaxDis = 6f;
        private bool DEBUG_ENABLED = false;
        private bool _allowMidPosDown = true;
        private bool _hasStaticTargetPos;
        private Vector3 _staticTargetPos;
        private float _attackOutDuration = 0.7f;
        private float _attackHangDuration = 0.2f;
        private float _attackInDuration = 0.9f;
        private float _splineWidthPos1 = 1.5f;
        private float _splineHeightPos1 = 1.5f;
        private float _splineWidthPos2 = 0.75f;
        private float _splineHeightPos2 = 0.75f;
        private float _splineWidthSafe = 0.3f;
        private bool _inAttackMove;
        private bool _goingOut;
        private bool _goingIn;
        private float _forwardOffset = 0.25f;
        private GPUC_ControlPoint[] _GPUSplineSegments;
        private float _tentacleRelLen;
        private Action _onAttackIsOutAction;
        private IEnumerator _currentRoutine;
        private int _tentacleRayCheckIndex;
        private Vector3 _localSpaceTargetPos;

        private bool _useVisibilityRaycastDuringTentacleAttack = false;
        private bool _useTentacleTunnelCheck = true;
        private double _tentacleAttackDamageRadiusIfNoTunnelCheck = 0.0f;
        private bool _hasTentacleTrap;
        private TentacleTrapEnemy? _tentacleTrap;
        private bool _useEyePosition;

        public float SplineWidthScaleMaxDis
        {
            set => _splineWidthScaleMaxDis = value;
            get => _splineWidthScaleMaxDis;
        }

        public Transform SourceAlign
        {
            set => _sourceAlign = value;
            get => _sourceAlign;
        }

        private PlayerAgent PlayerTarget { set; get; }

        private Vector3 PlayerTargetTentaclePos { set; get; }

        public void SetSplineLength(int len) => _splineLength = len;

        public float MinLengthWhenIn
        {
            set => _minLengthWhenIn = value;
            get => _minLengthWhenIn;
        }

        public float Damage { get; set; }

        public void SetTiming(float attackOut, float attackHang, float attackIn)
        {
            _attackOutDuration = attackOut;
            _attackHangDuration = attackHang;
            _attackInDuration = attackIn;
        }

        public void SetSplineStartForwardOffset(float offset) => _forwardOffset = offset;

        public void SetSplineSize(float widthPos1, float heightPos1, float widthPos2, float heightPos2)
        {
            _splineWidthPos1 = widthPos1;
            _splineHeightPos1 = heightPos1;
            _splineWidthPos2 = widthPos2;
            _splineHeightPos2 = heightPos2;
        }
        public void SetAttackSplineStartIndex(int index) => _attackSplineStartIndex = index;

        public Vector3 GetStaticTargetPos() => _staticTargetPos;

        public virtual void Setup(int splineLen, float damage, GPUCurvyType type, bool useEyePosition)
        {
            _GPUCurvyType = type;
            Sound = new CellSoundPlayer(gameObject.transform.position);
            Damage = damage;
            MinLengthWhenIn = 0.0f;
            _splineLength = splineLen;
            _GPUSplineSegments = new GPUC_ControlPoint[_splineLength];
            _attackOutDuration = 0.95f;
            _attackHangDuration = 0.05f;
            _attackInDuration = 1f;
            _splineWidthPos1 = 1.8f;
            _splineWidthPos2 = 1f;
            _splineWidthSafe = 0.3f;
            _useEyePosition = useEyePosition;
            SourceAlign = gameObject.transform;
            _tentacleTrap = gameObject.GetComponent<TentacleTrapEnemy>();
            _hasTentacleTrap = _tentacleTrap;
        }

        protected virtual void Update() => UpdateTargetPosition(); //needed?

        protected virtual void UpdateTargetPosition()
        {
            if (!PlayerTarget)
                return;
            PlayerTargetTentaclePos = _useEyePosition ? PlayerTarget.EyePosition : PlayerTarget.TentacleTarget.position;
        }

        protected void SetSplinePoint(int i, Vector3 pos) => _GPUSplineSegments[i].pos = pos;

        protected void SetAllSplinePoints(GPUC_ControlPoint[] spline)
        {
            _GPUSplineSegments = spline;
        }

        protected void SetSplinepointsSubArray(GPUC_ControlPoint[] splineSubArray, int offset = 0)
        {
            int num = Mathf.Min(_GPUSplineSegments.Length, splineSubArray.Length + offset);
            for (int index = offset; index < num; ++index)
                _GPUSplineSegments[index].pos = splineSubArray[index - offset].pos;
        }

        protected Vector3 GetSplinePoint(int i) => _GPUSplineSegments[i].pos;

        protected GPUC_ControlPoint[] GetAllSplinePoints() => _GPUSplineSegments;

        protected Vector3 GetTipPos()
        {
            Vector3 worldPos = SourceAlign.position;
            if (GPUCurvy != null)
                GPUCurvy.GetHeadPos(TentacleRelLen, out worldPos, out Vector3 _);
            return worldPos;
        }

        protected float TentacleRelLen
        {
            set => _tentacleRelLen = value;
            get => _tentacleRelLen;
        }

        public virtual void OnDead()
        {
            if (_currentRoutine != null)
                StopCoroutine(_currentRoutine.WrapToIl2Cpp());
            Sound.Recycle();
            DeAllocateGPUCurvy();
        }

        public virtual void OnTakeDamage()
        {
        }

        public virtual void OnHitreact()
        {
        }

        public virtual bool CanAttack() => !_inAttackMove;

        public virtual bool AttackIsDone()
        {
            if (!_inAttackMove)
                return true;
            return _goingIn && (double)TentacleRelLen < 0.75;
        }

        public virtual bool IsAttachedToTarget() => false;

        public void DeAllocateGPUCurvy()
        {
            if (GPUCurvy == null)
                return;
            GPUCurvy.IsVisible = false;
            GPUCurvy.Deallocate();
            GPUCurvy = null;
        }

        protected bool CurvyAllocated()
        {
            if (GPUCurvy == null && !GPUCurvyManager.TryAllocateGPUCurvy(_GPUCurvyType, out GPUCurvy))
                return false;
            GPUCurvy.FeedControlPositions(_GPUSplineSegments);
            GPUCurvy.FeedSettings(0.0f, 0.0f, transform.right);
            return true;
        }

        protected float GetRelativeLength(int numPoints)
        {
            return Mathf.Max(numPoints - 1f, 0.0f) / _splineLength;
        }

        private void LateUpdate()
        {
            if (GPUCurvy == null)
                return;
            if (DEBUG_ENABLED)
                GPUCurvy.DrawDebug();
            GPUCurvy.IsVisible = true;
            GPUCurvy.FeedControlPositions(_GPUSplineSegments);
            GPUCurvy.FeedSettings(TentacleRelLen, 1f);
            if (!DEBUG_ENABLED)
                return;
            for (int index = 0; index < _GPUSplineSegments.Length; ++index)
            {
                if (index > 0 && index < _GPUSplineSegments.Length - 1)
                    DebugDraw3D.DrawCone(_GPUSplineSegments[index].pos, _GPUSplineSegments[index + 1].pos, 0.05f, new Color(index * 0.2f, 1f, 1f));
            }
        }

        public void Attack(Agent target, Action onAttackIsOutAction = null)
        {
            PlayerTarget = target as PlayerAgent;
            _hasStaticTargetPos = false;
            if (DEBUG_ENABLED)
                Debug.Log("MovingEnemyTentacle.Attack, PlayerTarget: " + PlayerTarget);
            if (!PlayerTarget || !PlayerTarget.Damage && PlayerTarget.Damage.GrabbedAtAll)
                return;
            _onAttackIsOutAction = onAttackIsOutAction;
            DoAttack();
        }

        public void Attack(Vector3 targetPos, Action onAttackIsOutAction = null)
        {
            PlayerTarget = null;
            _hasStaticTargetPos = true;
            _staticTargetPos = targetPos;
            if (DEBUG_ENABLED)
                Debug.LogError("MovingEnemyTentacle.Attack, STATIC position! " + targetPos);
            _onAttackIsOutAction = onAttackIsOutAction;
            DoAttack();
        }

        public virtual void Release()
        {
            SwitchCoroutine(AttackIn(_attackInDuration));
        }

        protected virtual void DoAttack()
        {
            UpdateTargetPosition();
            if (DEBUG_ENABLED)
                Debug.Log("TentacleBase.DoAttack");
            if (!BuildAndUpdateAttackSpline())
                return;
            SwitchCoroutine(AttackOut(_attackOutDuration));
        }

        protected void SwitchCoroutine(IEnumerator coroutine)
        {
            if (_currentRoutine != null)
                StopCoroutine(_currentRoutine.WrapToIl2Cpp());
            StartCoroutine(coroutine.WrapToIl2Cpp());
            _currentRoutine = coroutine;
        }

        protected virtual bool BuildAndUpdateAttackSpline()
        {
            Vector3 startPos;
            Vector3 headPos;
            Vector3 targetPos;
            CalcBasePositions(out startPos, out headPos, out targetPos);
            _lastAttackSpline = BuildAttackSpline(startPos, headPos, targetPos);
            int num = DEBUG_ENABLED ? 1 : 0;
            if (DEBUG_ENABLED)
                Debug.Log("TentacleBase.BuildAndUpdateSpline, targetSpline len: " + _lastAttackSpline.Length);
            if (!CurvyAllocated())
            {
                Debug.LogError("MovingEnemyTentacleBase, Could not allocate GPUCurvy-tentacle, Global limit is met, unable to spawn curvy thing");
                return false;
            }
            if (_attackSplineStartIndex > 0)
                SetSplinepointsSubArray(_lastAttackSpline, _attackSplineStartIndex);
            else
                SetAllSplinePoints(_lastAttackSpline);
            GPUCurvy.IsVisible = true;
            GPUCurvy.FeedControlPositions(_GPUSplineSegments);
            GPUCurvy.FeedSettings(0.0f, 0.0f, transform.right);
            return true;
        }

        protected virtual GPUC_ControlPoint[] BuildAttackSpline(
          Vector3 startPos = default(Vector3),
          Vector3 headPos = default(Vector3),
          Vector3 targetPos = default(Vector3))
        {
            float one1 = MathUtil.RndMinusOneToOne();
            float num1 = _allowMidPosDown ? MathUtil.RndMinusOneToOne() : UnityEngine.Random.value;
            float one2 = MathUtil.RndMinusOneToOne();
            float num2 = _allowMidPosDown ? MathUtil.RndMinusOneToOne() : UnityEngine.Random.value;
            Vector3 vector3_1 = targetPos - startPos;
            double magnitude = (double)vector3_1.magnitude;
            Vector3 up = transform.up;
            Vector3 right = transform.right;
            Vector3 vector3_2 = headPos + vector3_1.normalized * 0.5f;
            Vector3 vector3_3 = startPos + vector3_1 * 0.3f;
            Vector3 vector3_4 = startPos + vector3_1 * 0.5f;
            float num3 = Mathf.Min(Mathf.Max(vector3_1.magnitude, 0.0f) / SplineWidthScaleMaxDis, 1f);
            float num4 = num3 * num3;
            Vector3 midPosWide1 = vector3_3 + right * _splineWidthPos1 * one1 * num4 + up * _splineHeightPos1 * num1 * num4;
            Vector3 midPosSafe1 = vector3_3 + right * _splineWidthSafe * one1 + up * _splineWidthSafe * num1;
            Vector3 validMidPos1 = GetValidMidPos(startPos, vector3_4, midPosWide1, midPosSafe1, DEBUG_ENABLED);
            Vector3 vector3_5 = startPos + vector3_1 * 0.7f;
            Vector3 midPosWide2 = vector3_5 + right * _splineWidthPos2 * one2 * num4 + up * _splineHeightPos2 * num2 * num4;
            Vector3 midPosSafe2 = vector3_5 + right * _splineWidthSafe * one2 + up * _splineWidthSafe * num2;
            Vector3 validMidPos2 = GetValidMidPos(vector3_4, targetPos, midPosWide2, midPosSafe2, DEBUG_ENABLED);
            GPUC_ControlPoint[] gpucControlPointArray = new GPUC_ControlPoint[7]
            {
      new GPUC_ControlPoint() { pos = startPos },
      new GPUC_ControlPoint() { pos = headPos },
      new GPUC_ControlPoint() { pos = vector3_2 },
      new GPUC_ControlPoint() { pos = validMidPos1 },
      new GPUC_ControlPoint() { pos = vector3_4 },
      new GPUC_ControlPoint() { pos = validMidPos2 },
      new GPUC_ControlPoint() { pos = targetPos }
            };
            if (DEBUG_ENABLED)
                Debug.Log("TentacleBase.BuildTargetSpline, returning spline with len : " + gpucControlPointArray.Length);
            return gpucControlPointArray;
        }

        protected virtual void CalcBasePositions(
          out Vector3 startPos,
          out Vector3 headPos,
          out Vector3 targetPos)
        {
            startPos = SourceAlign.position;
            targetPos = startPos + SourceAlign.forward;
            if (_hasStaticTargetPos)
                targetPos = _staticTargetPos;
            else if (PlayerTarget)
                targetPos = PlayerTargetTentaclePos;
            Vector3 vector3 = targetPos - startPos;
            headPos = startPos + SourceAlign.forward * _forwardOffset;
        }

        protected virtual void UpdateSplinePositions(bool updateTarget)
        {
            Vector3 startPos;
            Vector3 headPos;
            Vector3 targetPos;
            CalcBasePositions(out startPos, out headPos, out targetPos);
            SetSplinePoint(0, startPos);
            SetSplinePoint(1, headPos);
            if (!updateTarget)
                return;
            SetSplinePoint(_splineLength - 1, targetPos);
        }

        protected IEnumerator AttackOut(float duration)
        {
            if (DEBUG_ENABLED)
                Debug.Log("TentacleBase.AttackOut START");
            _inAttackMove = true;
            _goingOut = true;
            _goingIn = false;
            float timer = 0.0f;
            RaycastHit rayHit = new RaycastHit();
            int hitIndex = 0;
            while ((double)timer <= (double)duration)
            {
                OnDuringAttackOutTime(timer / duration, duration - timer);
                if (_retractOnTentacleCollision && !_hasStaticTargetPos && StepTentacleRayCheck(ref rayHit, ref hitIndex))
                {
                    if (DEBUG_ENABLED)
                        Debug.LogError("Spline hit collision, abort!");
                    SwitchCoroutine(AttackIn(_attackInDuration));
                }
                bool flag1 = true;
                bool flag2 = true;
                if (_useTentacleTunnelCheck && !_hasStaticTargetPos)
                    flag1 = CheckTargetInAttackTunnel();
                if (_useVisibilityRaycastDuringTentacleAttack && PlayerTarget)
                    flag2 = !Physics.Linecast(gameObject.transform.position, PlayerTargetTentaclePos, LayerManager.MASK_DEFAULT);
                UpdateSplinePositions(flag1 & flag2);
                float relativeLength = GetRelativeLength(_attackSplineStartIndex);
                TentacleRelLen = Easing.EaseInExpo(timer, relativeLength, 1f - relativeLength, duration);
                timer += Clock.Delta;
                yield return null;
            }
            _goingOut = false;
            TentacleRelLen = 1f;
            if (DEBUG_ENABLED)
                Debug.Log("TentacleBase.AttackOut END");
            if (_onAttackIsOutAction != null)
                _onAttackIsOutAction();
            OnAttackIsOut();
        }

        protected virtual void OnDuringAttackOutTime(float timeRel, float timeRemain)
        {
        }

        protected virtual void OnDuringAttackInTime(float timeRel, float timeRemain)
        {
        }

        protected bool StepTentacleRayCheck(ref RaycastHit rayHit, ref int hitIndex, int loopAtIndex = -1)
        {
            bool flag = false;
            loopAtIndex = loopAtIndex < 0 ? _splineLength - 1 : loopAtIndex;
            if (_tentacleRayCheckIndex >= loopAtIndex)
                _tentacleRayCheckIndex = 0;
            Vector3 splinePoint = GetSplinePoint(_tentacleRayCheckIndex);
            Vector3 vector3 = GetSplinePoint(_tentacleRayCheckIndex + 1) - splinePoint;
            Color green = Color.green;
            if (Physics.Raycast(splinePoint, vector3.normalized, out rayHit, vector3.magnitude, LayerManager.MASK_TENTACLE_BLOCKERS))
            {
                Color red = Color.red;
                flag = true;
            }
            ++_tentacleRayCheckIndex;
            return flag;
        }

        protected virtual void OnAttackIsOut()
        {
            SwitchCoroutine(AttackHangTime(_attackHangDuration));
        }

        protected virtual void OnAttackIsIn() => DeAllocateGPUCurvy();

        protected virtual bool CheckTargetInAttackTunnel()
        {
            if (PlayerTarget)
            {
                _localSpaceTargetPos = gameObject.transform.InverseTransformPoint(PlayerTargetTentaclePos);
                if ((_localSpaceTargetPos.x > 2.5 || _localSpaceTargetPos.x < -2.5 || _localSpaceTargetPos.z < 0.0) && _localSpaceTargetPos.sqrMagnitude >= 4.0)
                    return false;
            }
            return true;
        }

        protected IEnumerator AttackHangTime(float duration)
        {
            if (DEBUG_ENABLED)
                Debug.Log("TentacleBase.AttackHangTime START");
            bool flag1 = CheckTargetInAttackTunnel();
            if (DEBUG_ENABLED)
            {
                object[] objArray = new object[10];
                objArray[0] = "AttackHangTime, IsMaster: ";
                bool flag2 = SNet.IsMaster;
                objArray[1] = flag2.ToString();
                objArray[2] = " PlayerTarget: ";
                objArray[3] = PlayerTarget;
                objArray[4] = " PlayerTarget setup: ";
                flag2 = PlayerTarget && PlayerTarget.Damage.IsSetup;
                objArray[5] = flag2.ToString();
                objArray[6] = ", InTunnel: ";
                objArray[7] = flag1.ToString();
                objArray[8] = " m_localSpaceTargetPos_ ";
                objArray[9] = _localSpaceTargetPos.ToDetailedString();
                Debug.LogError(string.Concat(objArray));
            }
            if (SNet.IsMaster && _hasStaticTargetPos)
            {
                RaycastHit hitInfo;
                if (!Physics.Linecast(gameObject.transform.position, _staticTargetPos, out hitInfo, LayerManager.MASK_DEFAULT))
                    hitInfo.collider.GetComponent<IDamageable>()?.TentacleAttackDamage(Damage, null, _staticTargetPos);
            }
            else if (SNet.IsMaster && PlayerTarget && PlayerTarget.Damage.IsSetup)
            {
                if (!_useTentacleTunnelCheck ? (double)(PlayerTarget.TentacleTarget.position - GetTipPos()).magnitude < _tentacleAttackDamageRadiusIfNoTunnelCheck : flag1)
                    PlayerTarget.Damage.TentacleAttackDamage(Damage, null, PlayerTargetTentaclePos);
            }
            if (_hasTentacleTrap)
            {
                if ((PlayerTarget.TentacleTarget.position - GetTipPos()).magnitude < 0.5f)
                {
                    _tentacleTrap.AttachToTarget(PlayerTarget);
                    duration = 999f;
                }
            }
            _inAttackMove = true;
            float timer = 0.0f;
            while ((double)timer <= (double)duration)
            {
                bool flag3 = true;
                if (_useVisibilityRaycastDuringTentacleAttack && PlayerTarget)
                    flag3 = !Physics.Linecast(gameObject.transform.position, PlayerTargetTentaclePos, LayerManager.MASK_DEFAULT);
                flag1 = !_useTentacleTunnelCheck || CheckTargetInAttackTunnel();
                UpdateSplinePositions(flag3 & flag1);
                timer += Clock.Delta;
                yield return null;
            }
            if (DEBUG_ENABLED)
                Debug.Log("TentacleBase.AttackHangTime END");
            SwitchCoroutine(AttackIn(_attackInDuration));
        }

        protected IEnumerator AttackIn(float duration)
        {
            if (DEBUG_ENABLED)
                Debug.Log("TentacleBase.AttackIn START");
            _goingIn = true;
            _goingOut = false;
            float timer = 0.0f;
            float start = TentacleRelLen;
            while ((double)timer <= (double)duration)
            {
                OnDuringAttackInTime(timer / duration, duration - timer);
                UpdateSplinePositions(false);
                TentacleRelLen = Mathf.Max(Easing.EaseOutCirc(timer, start, -1f * start, duration), MinLengthWhenIn);
                timer += Clock.Delta;
                yield return null;
            }
            TentacleRelLen = MinLengthWhenIn;
            _inAttackMove = false;
            _goingIn = false;
            OnAttackIsIn();
            if (DEBUG_ENABLED)
                Debug.Log("TentacleBase.AttackIn END");
        }

        protected Vector3 GetValidMidPos(
          Vector3 startPos,
          Vector3 endPos,
          Vector3 midPosWide,
          Vector3 midPosSafe,
          bool debugEnabled = false)
        {
            float duration = 5f;
            float num1 = 0.2f;
            Vector3 right = transform.right;
            Vector3 validMidPos = midPosWide;
            if (_collisionCheck)
            {
                Vector3 direction1 = midPosWide - startPos;
                bool flag = false;
                RaycastHit hitInfo1;
                if (Physics.Raycast(startPos, direction1, out hitInfo1, direction1.magnitude, LayerManager.MASK_TENTACLE_BLOCKERS))
                {
                    float num2 = Mathf.Abs(Vector3.Dot(direction1.normalized * hitInfo1.distance, right));
                    if (debugEnabled)
                        Debug.Log("CheckCollisionForMidPos dotSide: " + num2);
                    if ((double)num2 < (double)num1 * 2.0)
                    {
                        flag = true;
                        validMidPos = midPosSafe;
                    }
                    else
                        validMidPos = hitInfo1.point - direction1 * num1;
                    if (debugEnabled)
                    {
                        Debug.DrawLine(startPos, validMidPos, Color.yellow, duration);
                        DebugDraw3D.DrawSphere(hitInfo1.point, 0.2f, Color.yellow, duration);
                    }
                }
                else if (debugEnabled)
                    Debug.DrawLine(startPos, midPosWide, Color.green, duration);
                if (!flag)
                {
                    Vector3 direction2 = endPos - validMidPos;
                    RaycastHit hitInfo2;
                    if (Physics.Raycast(validMidPos, direction2, out hitInfo2, direction2.magnitude, LayerManager.MASK_TENTACLE_BLOCKERS))
                    {
                        if (debugEnabled)
                        {
                            Debug.DrawLine(validMidPos, hitInfo2.point, Color.red, duration);
                            DebugDraw3D.DrawSphere(hitInfo2.point, 0.1f, Color.red, duration);
                        }
                        validMidPos = midPosSafe;
                    }
                    else if (debugEnabled)
                        Debug.DrawLine(validMidPos, endPos, Color.green, duration);
                }
            }
            int num3 = debugEnabled ? 1 : 0;
            return validMidPos;
        }
    }
}
