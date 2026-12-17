# CustomizeDoorSpeed
🉑修改门的开关速度
**⚠️：在修改本身就不用通电的门（比如WoodenDoor）的时候，PoweredSpeed 和 UnpoweredSpeed两个值均要修改**

```json
{
  "Description": "Customize Door Speed 配置：按门的 PrefabID 精确匹配，仅修改下方列出且 Enabled 为 true 的门（不会误伤遗迹门与火箭舱门）。速度值越大开关门越快，最小下限 0.01，设为负数表示保持原版。",
  "Doors": {
    "Door": {
      "Name": "气动门 (Pneumatic Door, 原版未通电/通电: 1.0 / 1.0)",
      "Enabled": true,
      "UnpoweredSpeed": 1.0,
      "PoweredSpeed": 1.0
    },
    "ManualPressureDoor": {
      "Name": "手动气闸 (Manual Airlock, 原版未通电/通电: 1.0 / 1.0)",
      "Enabled": true,
      "UnpoweredSpeed": 1.0,
      "PoweredSpeed": 1.0
    },
    "PressureDoor": {
      "Name": "机械气闸 (Mechanized Airlock, 原版未通电/通电: 0.65 / 5.0)",
      "Enabled": true,
      "UnpoweredSpeed": 0.65,
      "PoweredSpeed": 5.0
    },
    "BunkerDoor": {
      "Name": "地堡门 (Bunker Door, 原版未通电/通电: 0.01 / 0.1)",
      "Enabled": true,
      "UnpoweredSpeed": 0.01,
      "PoweredSpeed": 0.1
    },
    "InsulatedDoor": {
      "Name": "隔热门 (Insulated Door, 原版未通电/通电: 1.0 / 1.0)",
      "Enabled": true,
      "UnpoweredSpeed": 1.0,
      "PoweredSpeed": 1.0
    },
    "WoodenDoor": {
      "Name": "木门/柳条门 (Wood Door, 原版未通电/通电: 1.0 / 1.0)",
      "Enabled": true,
      "UnpoweredSpeed": 1.0,
      "PoweredSpeed": 1.0
    }
  }
}

