using NaughtyAttributes;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class PlayerView : MonoBehaviour
{
    [SerializeField] private NavMeshAgent nav;

    [Scene]
    [SerializeField] private string sceneName;
    [SerializeField] LayerMask layerMask;



    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            MovePoint();
        }
    }

    private void MovePoint()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray ,out hit))
        {
            NavMeshHit navHit;

            if (NavMesh.SamplePosition(hit.point, out navHit, 1.0f, NavMesh.AllAreas))
            {
                nav.SetDestination(navHit.position);
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.layer == layerMask)
        {
            SceneManager.LoadScene(sceneName);
        }
    }
}
