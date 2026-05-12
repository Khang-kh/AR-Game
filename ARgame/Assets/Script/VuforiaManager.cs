using UnityEngine;
using Vuforia;
using System.Collections.Generic;

public class VuforiaManager : MonoBehaviour
{
    [System.Serializable]
    public struct TargetMapping
    {
        public string targetName;    // Tên của Image Target trong Vuforia database
        public GameObject prefab;    // Prefab tương ứng muốn sinh ra
        public bool canFly; // Biến để xác định xem đối tượng này có thể bay hay không, có thể được sử dụng để điều khiển logic di chuyển sau này nếu cần thiết
    }

    public List<TargetMapping> mappings; // Danh sách các cặp Target-Prefab
    private Dictionary<string, GameObject> spawnedObjects = new Dictionary<string, GameObject>();
    public GameObject targetObj;
    public TargetMapping currentActiveMapping;
    void Start()
    {
        // Đăng ký sự kiện toàn cục cho tất cả các Observer (Target)
        var observers = FindObjectsByType<ObserverBehaviour>(FindObjectsSortMode.None);
        foreach (var observer in observers)
        {
            observer.OnTargetStatusChanged += OnStatusChanged;
        }
    }

    private void OnStatusChanged(ObserverBehaviour behaviour, TargetStatus status)
    {
        string tName = behaviour.TargetName;

        if (status.Status == Status.TRACKED || status.Status == Status.EXTENDED_TRACKED)
        {
            SpawnForTarget(tName, behaviour.transform);
        }
        else
        {
            DespawnForTarget(tName);
        }
    }

    void SpawnForTarget(string targetName, Transform parent)
    {
        // Tìm prefab đúng trong danh sách mapping
        foreach (var map in mappings)
        {
            if (map.targetName == targetName && !spawnedObjects.ContainsKey(targetName))
            {
                GameObject obj = Instantiate(map.prefab, parent.position, parent.rotation);
                AddComponentScript(obj); // Thêm component Movement vào đối tượng vừa sinh ra nếu cần thiết
                obj.transform.SetParent(parent);
                obj.transform.localScale = Vector3.one * 4 ; 
                spawnedObjects.Add(targetName, obj);
                targetObj = obj; // gán đối tượng vừa sinh ra vào biến public để dễ dàng truy cập từ Inspector nếu cần thiết
                currentActiveMapping = map; // Lưu lại mapping hiện tại để có thể sử dụng thông tin về khả năng bay sau này nếu cần thiết
                break;
            }
        }
    }

    void DespawnForTarget(string targetName)
    {
        if (spawnedObjects.ContainsKey(targetName))
        {
            Destroy(spawnedObjects[targetName]);
            spawnedObjects.Remove(targetName);
            targetObj = null; // xóa tham chiếu đến đối tượng đã bị hủy để tránh lỗi truy cập sau này nếu cần thiết
            currentActiveMapping = new TargetMapping(); // reset mapping hiện tại khi mất target, có thể điều chỉnh logic này nếu muốn giữ lại thông tin về target đã mất để sử dụng sau này nếu cần thiết
        }
    }
    void AddComponentScript(GameObject target) // Hàm này có thể được gọi sau khi sinh ra đối tượng để thêm component Movement vào target nếu cần thiết
    {
        // kiểm tra nếu không có component
        if(target.GetComponent<Movement>() == null)
        {
            target.AddComponent<Movement>();
        }
        if(target.GetComponent<Animation>() == null)
        {
            target.AddComponent<Animation>();
        }
    }
}