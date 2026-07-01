using UnityEngine;

public class Woodworks : MonoBehaviour, IInteractable
{
    public GameObject menu;
    [SerializeField] private GameObject workerPrefab;
    [SerializeField] private Transform workerSpawnPoint;
    [SerializeField] private Transform workersParent;
    [SerializeField] private Transform treePoint;
    [SerializeField] private GamingResources res;

    void Start()
    {
        menu.SetActive(false);
    }

    void IInteractable.ShowUI()
    {
        menu.SetActive(true);
    }

    void IInteractable.HideUI()
    {
        menu.SetActive(false);
    }

    void IInteractable.Interact() { }

    public void Upgrade()
    {
        res.woodLevel++;
        Debug.Log("Woodworks upgraded");
    }

    public void CreateWorker()
    {
        res.woodWorkers++;
        GameObject new_worker = Instantiate(workerPrefab, workersParent);
        new_worker.transform.position = workerSpawnPoint.position;
        Worker new_worker2 = new_worker.GetComponent<Worker>();
        new_worker2.spawnPoint = this.workerSpawnPoint;
        new_worker2.resourcePoint = this.treePoint;
        new_worker2.res = this.res;
        new_worker2.type = Worker.WorkerType.Wood;
        Debug.Log("Wood worker created");
    }
}
