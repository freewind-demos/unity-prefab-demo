using UnityEngine;

/// <summary>
/// 演示预制体(Prefab)的使用
/// 预制体是可复用的游戏对象模板
/// </summary>
public class PrefabDemo : MonoBehaviour
{
    public GameObject bulletPrefab; // 在Inspector中拖入预制体

    void Update()
    {
        // 点击鼠标左键发射
        if (Input.GetMouseButtonDown(0))
        {
            Fire();
        }
    }

    void Fire()
    {
        if (bulletPrefab == null)
        {
            Debug.LogError("请先在Inspector中Assign子弹预制体");
            return;
        }

        // 实例化预制体
        GameObject bullet = Instantiate(bulletPrefab);

        // 设置位置
        bullet.transform.position = transform.position + transform.forward;

        // 设置旋转
        bullet.transform.rotation = transform.rotation;

        // 5秒后自动销毁
        Destroy(bullet, 5f);
    }
}
