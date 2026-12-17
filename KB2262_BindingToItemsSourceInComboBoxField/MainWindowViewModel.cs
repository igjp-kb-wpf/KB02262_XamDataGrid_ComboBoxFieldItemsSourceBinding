using KB2262_BindingToItemsSourceInComboBoxField.Infrastructure;
using KB2262_BindingToItemsSourceInComboBoxField.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KB2262_BindingToItemsSourceInComboBoxField
{
    internal class MainWindowViewModel : ObservableObject
    {
		// XamDataGridに表示する人データ
		private ObservableCollection<Person> _people;

		public ObservableCollection<Person> People
		{
			get { return _people; }
			set { _people = value; }
		}

		// ComboBoxFieldのコンボの中身に表示する県データ
		public List<Prefecture> Prefectures { get; set; }

		// コンストラクター
		public MainWindowViewModel()
		{
			// 県データの作成
			Prefectures = new List<Prefecture>();
			Prefectures.Add(new Prefecture() { PrefectureCode = 13, PrefectureName = "東京都" });
			Prefectures.Add(new Prefecture() { PrefectureCode = 27, PrefectureName = "大阪府" });

			// 人データの作成
			_people = new ObservableCollection<Person>();
			_people.Add(new Person() { Name = "相田 早希", PrefectureCode = 13 });
			_people.Add(new Person() { Name = "冨田 結衣", PrefectureCode = 13 });
			_people.Add(new Person() { Name = "高山 御喜家", PrefectureCode = 27 });

		}   // End of ctor
	}
}
