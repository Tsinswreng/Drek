---

name: srecordator-doc

description: Srecordator項目的文檔。開發Srecordator項目時必須閱讀此skill

---

## CodeDoc文檔

 看 skills/tsinswreng-csharp-code-doc 然後看 `Srecordator.Doc/proj/Srecordator.Doc/Catalog.cs` 

## Spec

 

### Intro

 Srecordator 是 主要面向安卓平臺的錄音工具 使用C# .NET10 + Avalonia 12 

### Structure

 

#### Srecordator.Core

 核心層 平臺無關 充當抽象 

#### Srecordator.Frontend/

 前端。在proj/下有多個程序集 

##### Srecordator.Ui

 通用平臺無關 UI。 依賴抽像層而非實現。只能引用Srecordator.Core

 

##### Srecordator.Android

 安卓適配層與程序入口。可以引用後端具體實現 

##### Srecordator.Windows

 Windows適配層與程序入口。 當前僅用于UI調試 可以引用後端具體實現
