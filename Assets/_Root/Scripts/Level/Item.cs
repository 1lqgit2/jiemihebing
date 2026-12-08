using UnityEngine;
//源码网站 开vpn全局模式打开 https://web3incubators.com/
//客服联系方式 https://web3incubators.com/kefu.html
public abstract class Item : MonoBehaviour, IUnit
{
    public GameObject ThisGameObject => gameObject;
    public EUnitState State { get; set; }
    public virtual EUnitType Type { get; } = EUnitType.Item;
    public virtual void DarknessRise() { }
    public virtual void LightReturn() { }
    public abstract void Collect(IUnit affectTarget);
    public ItemType EquipType = ItemType.None;
}