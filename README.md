# XamDataGrid ComboBoxField の ItemsSource にビューモデルのリストをバインドする

XamDataGrid の `ComboBoxField` が表示する選択肢 (`ItemsSource`) に、ViewModel のリストをバインドするサンプルです。
県コードと県名を持つ `Prefecture` のリストを ViewModel に持たせ、`ComboBoxField` の `ItemsSource` に `FieldBinding` でバインドします。
グリッド側のデータ (`Person`) は県コードだけを持ち、`ValuePath` と `DisplayMemberPath` で県名を表示します。

詳しい解説は、KB 記事「[XamDataGrid ComboBoxField の ItemsSource にビューモデルのリストをバインドする](https://kb.jp.infragistics.com/?p=2262)」を参照してください。

## ポイント

- [MainWindow.xaml](KB2262_BindingToItemsSourceInComboBoxField/MainWindow.xaml): `ComboBoxField` の `ItemsSource="{igDP:FieldBinding Prefectures}"`、`ValuePath="PrefectureCode"`、`DisplayMemberPath="PrefectureName"` が中心です。
- [MainWindowViewModel.cs](KB2262_BindingToItemsSourceInComboBoxField/MainWindowViewModel.cs): 人のデータ (`People`) と県のデータ (`Prefectures`) を作っています。

## 実行方法

Visual Studio でソリューション `KB2262_BindingToItemsSourceInComboBoxField.sln` を開いて実行してください。
ターゲットフレームワークは .NET Framework 4.8 で、Infragistics WPF 19.2 のアセンブリ (`InfragisticsWPF4.*`) を参照しています。Infragistics のアセンブリはリポジトリに含めていないため、Ultimate UI for WPF をインストールするなどして、参照を解決してください。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
