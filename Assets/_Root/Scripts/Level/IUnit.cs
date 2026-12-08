public interface IUnit
{
    UnityEngine.GameObject ThisGameObject { get; }
    EUnitState State { get; set; }
//源码网站 开vpn全局模式打开 https://web3incubators.com/
//客服联系方式 https://web3incubators.com/kefu.html
    EUnitType Type { get; }

    /// <summary>
    /// object active
    /// </summary>
    void DarknessRise();

    /// <summary>
    /// object deactive
    /// </summary>
    void LightReturn();
}