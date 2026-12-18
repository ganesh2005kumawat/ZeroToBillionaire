using UnityEngine;
public class ShopInteraction : MonoBehaviour
{
    public enum ActionType { BuyStock, ServeCustomer, HireStaff, UpgradeShop, EndDay }
    public ActionType action;
    public void Interact() { if(GameManager.I==null)return; switch(action){case ActionType.BuyStock:GameManager.I.BuyStock();break;case ActionType.ServeCustomer:GameManager.I.ServeCustomer();break;case ActionType.HireStaff:GameManager.I.HireStaff();break;case ActionType.UpgradeShop:GameManager.I.UpgradeShop();break;case ActionType.EndDay:GameManager.I.EndDay();break;} }
}
