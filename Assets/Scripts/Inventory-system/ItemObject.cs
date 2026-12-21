//using System.Xml.Linq;
//using UnityEngine;

//public class ItemObject : MonoBehaviour
//{
//    [SerializeField] private ItemSO m_ItemData;
//    public void ItemPickUp()
//    {
//        InventoryManager.Instance.OnItemPickedUp(m_ItemData);
//        Destroy(gameObject);
//    }

//    private void OnTriggerEnter2D(Collider2D collision)
//    {
//        if(collision.gameObject.tag == "Player")
//        {
//            ItemPickUp();
//        }
//    }
//}
