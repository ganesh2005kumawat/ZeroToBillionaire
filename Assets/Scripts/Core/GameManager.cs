using UnityEngine;
using System;
public class GameManager : MonoBehaviour
{
    public static GameManager I { get; private set; }
    public GameData Data { get; private set; }
    public event Action OnChanged;
    public event Action<string> OnMessage;
    float dayTimer;
    void Awake() { if (I != null && I != this) { Destroy(gameObject); return; } I = this; Data = SaveSystem.Load(); }
    void Update() { dayTimer += Time.deltaTime; if (dayTimer >= 240f) { dayTimer = 0; EndDay(); } }
    void Notify(string s) { OnMessage?.Invoke(s); OnChanged?.Invoke(); }
    public void BuyStock() { if (Data.cash < 120) { Notify("Not enough cash (₹120 required)."); return; } Data.cash -= 120; Data.stock += 10; Notify("10 stock units delivered."); Save(); }
    public void ServeCustomer() { if (Data.stock <= 0) { Notify("Out of stock! Buy supplies."); return; } Data.stock--; Data.cash += 80; Data.totalRevenue += 80; Data.customersServed++; Data.reputation += 2; Data.energy = Mathf.Max(0, Data.energy - 1.2f); Notify("Sale complete: +₹80"); Save(); }
    public void HireStaff() { if (Data.staff >= 5) { Notify("Maximum staff reached."); return; } if (Data.cash < 1500) { Notify("Hiring costs ₹1,500."); return; } Data.cash -= 1500; Data.staff++; Notify("Employee hired."); Save(); }
    public void UpgradeShop() { int cost = 2500 * Data.shopLevel; if (Data.shopLevel >= 5) { Notify("Shop fully upgraded."); return; } if (Data.cash < cost) { Notify("Upgrade costs ₹" + cost); return; } Data.cash -= cost; Data.shopLevel++; Notify("Shop upgraded to level " + Data.shopLevel); Save(); }
    public void EndDay() { int wages = Data.staff * 120; int rent = 100 + (Data.shopLevel - 1) * 40; int result = Data.totalRevenue - wages - rent; Data.cash += result; Data.day++; Data.totalRevenue = 0; Data.customersServed = 0; Data.energy = 100; Data.hunger = 100; Notify("Day closed. Operating result: ₹" + result); Save(); }
    public void Save() { SaveSystem.Save(Data); OnChanged?.Invoke(); }
}
