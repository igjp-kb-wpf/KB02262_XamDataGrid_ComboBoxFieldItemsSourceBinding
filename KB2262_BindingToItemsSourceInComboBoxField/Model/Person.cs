using KB2262_BindingToItemsSourceInComboBoxField.Infrastructure;
using System;

namespace KB2262_BindingToItemsSourceInComboBoxField.Model
{
	internal class Person : ObservableObject
    {
		// 氏名
		private String _name;

		public String Name
		{
			get { return _name; }
			set { _name = value; OnPropertyChanged(); }
		}

		// 都道府県コード
		private int _prefectureCode;

		public int PrefectureCode
		{
			get { return _prefectureCode; }
			set { _prefectureCode = value; OnPropertyChanged(); }
		}

		// コンストラクター
		public Person()
		{

		}	// End of ctor

	}
}
