using UnityEngine;

public class RotationYAnim : MonoBehaviour
{
  [SerializeField] GameObject target;
  [SerializeField] float rotationSpeed = 90f;

  void Update()
  {
    target.transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
  }
}
