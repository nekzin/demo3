using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

    // OrderViewModel.cs
    namespace demo3
    {
        /// <summary>
        /// Модель представления для отображения заказа в интерфейсе
        /// </summary>
        public class OrderViewModel
        {
            /// <summary>
            /// Номер заказа (PK из таблицы "Заказ")
            /// </summary>
            public int НомерЗаказа { get; set; }

            /// <summary>
            /// Артикулы товаров в заказе, объединённые через запятую
            /// (например: "ART-001, ART-002")
            /// </summary>
            public string? АртикулЗаказа { get; set; }

            /// <summary>
            /// Статус заказа (например: "В обработке", "Доставлен")
            /// </summary>
            public string? СтатусЗаказа { get; set; }

            /// <summary>
            /// Адрес пункта выдачи (текстовое поле из связанной таблицы "Пункты выдачи")
            /// </summary>
            public string? АдресПунктаВыдачи { get; set; }

            /// <summary>
            /// Дата создания заказа
            /// </summary>
            public DateTime? ДатаЗаказа { get; set; }

            /// <summary>
            /// Планируемая или фактическая дата доставки
            /// </summary>
            public DateTime? ДатаДоставки { get; set; }
        }
    }

