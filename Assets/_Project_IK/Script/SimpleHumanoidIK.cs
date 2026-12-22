using UnityEngine;

[RequireComponent (typeof(Animator))]
public class SimpleHumanoidIK : MonoBehaviour
{
    [SerializeField] private Transform _rightHandTarget;
    [SerializeField , Range(0,1)] private float _rightHandWeight = 1f;

    [SerializeField] private Transform _leftHandTarget;
    [SerializeField , Range(0,1)] private float _leftHandWeight = 1f;

    [SerializeField] private Transform _rightFootTarget;
    [SerializeField , Range(0,1)] private float _rightFootWeight = 1f;

    [SerializeField] private Transform _leftFootTarget;
    [SerializeField , Range(0,1)] private float _leftFootWeight = 1f;

    private Animator _animator;

    void Start()
    {
        _animator = GetComponent<Animator>();
    }

    private void OnAnimatorIK(int layerIndex)
    {
        if (_animator == null) return;

        if (_rightHandTarget != null)
        {
            SetIKParam(AvatarIKGoal.RightHand, _rightHandTarget, _rightHandWeight);
        }
        if (_leftHandTarget != null)
        {
            SetIKParam(AvatarIKGoal.LeftHand, _leftHandTarget, _leftHandWeight);
        }
        if (_rightFootTarget != null)
        {
            SetIKParam(AvatarIKGoal.RightFoot, _rightFootTarget, _rightFootWeight);
        }
        if (_leftFootTarget != null)
        {
            SetIKParam(AvatarIKGoal.LeftFoot, _leftFootTarget, _leftFootWeight);
        }

    }

    private void SetIKParam(AvatarIKGoal goal, Transform target, float weight)
    {
        if (target == null) return;

        _animator.SetIKPositionWeight(goal, weight);
        _animator.SetIKRotationWeight(goal, weight);
        _animator.SetIKPosition(goal, target.position);
        _animator.SetIKRotation(goal, target.rotation);
    }
}