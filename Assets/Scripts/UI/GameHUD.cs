using UnityEngine;
using UnityEngine.UI;
public class GameHUD : MonoBehaviour
{
    public Text statusText, messageText, businessText;
    void Start() { if(GameManager.I!=null){GameManager.I.OnChanged+=Refresh;GameManager.I.OnMessage+=ShowMessage;} Refresh(); }
    void OnDestroy() { if(GameManager.I!=null){GameManager.I.OnChanged-=Refresh;GameManager.I.OnMessage-=ShowMessage;} }
    public void Refresh() { if(GameManager.I==null)return; var d=GameManager.I.Data; if(statusText)statusText.text="₹"+d.cash.ToString("N0")+"   DAY "+d.day+"   STOCK "+d.stock+"\nREP "+d.reputation+"   ENERGY "+d.energy.ToString("0"); if(businessText)businessText.text="YOUR STORE\nLEVEL "+d.shopLevel+"\nSTAFF "+d.staff+"\nSERVED "+d.customersServed; }
    public void ShowMessage(string s){if(messageText)messageText.text=s;}
    public void BuyStock(){GameManager.I?.BuyStock();} public void Serve(){GameManager.I?.ServeCustomer();} public void Hire(){GameManager.I?.HireStaff();} public void Upgrade(){GameManager.I?.UpgradeShop();} public void Sleep(){GameManager.I?.EndDay();}
}
