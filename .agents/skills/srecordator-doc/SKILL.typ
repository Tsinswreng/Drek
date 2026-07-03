#import "@preview/tsinswreng-auto-heading:0.1.0": auto-heading
#let H = auto-heading;
\-\-\-

name: srecordator-doc

description: Srecordator項目的文檔。開發Srecordator項目時必須閱讀此skill

\-\-\-

#H[CodeDoc文檔][
	看 skills/tsinswreng-csharp-code-doc
	然後看 `Srecordator.Doc/proj/Srecordator.Doc/Catalog.cs`
]

#H[Spec][
	#H[Intro][
		Srecordator 是 主要面向安卓平臺的錄音工具
		使用C\# .NET10 + Avalonia 12
	]

	#H[Structure][
		#H[Srecordator.Core][
			核心層
			平臺無關 充當抽象
		]
		
		#H[Srecordator.Frontend/][
			前端。在proj/下有多個程序集
			#H[Srecordator.Ui][
				通用平臺無關 UI。
				依賴抽像層而非實現。只能引用Srecordator.Core
				
			]
			#H[Srecordator.Android][
				安卓適配層與程序入口。可以引用後端具體實現
			]
			#H[Srecordator.Windows][
				Windows適配層與程序入口。
				當前僅用于UI調試
				可以引用後端具體實現
			]
		]
	]
]
