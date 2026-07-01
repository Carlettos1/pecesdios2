using UnityEngine;

public class Stoneworks : MonoBehaviour, IInteractable
{
    public GameObject menu;
    [SerializeField] private GameObject workerPrefab;
    [SerializeField] private Transform workerSpawnPoint;
    [SerializeField] private Transform workersParent;
    [SerializeField] private Transform stonePoint;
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
        res.stoneLevel++;
        Debug.Log("Stoneworks upgraded");
    }

    public void CreateWorker()
    {
        res.stoneWorkers++;
        GameObject new_worker = Instantiate(workerPrefab, workersParent);
        new_worker.transform.position = workerSpawnPoint.position;
        Worker new_worker2 = new_worker.GetComponent<Worker>();
        new_worker2.spawnPoint = this.workerSpawnPoint;
        new_worker2.resourcePoint = this.stonePoint;
        new_worker2.res = this.res;
        new_worker2.type = Worker.WorkerType.Stone;
        Debug.Log("Stone worker created");
    }

}
