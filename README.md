# Unity Prefab Demo

## 简介

演示Unity预制体(Prefab)的使用。

## 基本原理

预制体是存储在项目中的游戏对象模板，可在场景中多次实例化。

## 教程

### 创建预制体

1. 在场景中创建GameObject
2. 设置好组件和属性
3. 拖到Project窗口
4. 删除场景中的原物体

### 实例化

```csharp
// 完整实例化
GameObject obj = Instantiate(prefab);
obj.transform.position = position;
obj.transform.rotation = rotation;

// 简写
GameObject obj = Instantiate(prefab, position, rotation);
```

### 预制体变体

预制体变体可以覆盖和扩展原始预制体的属性。
