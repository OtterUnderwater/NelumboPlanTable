using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using PlanTable.Models;

namespace PlanTable.Services
{
    public class PlanRepository
    {
        private string _connection;
        public PlanRepository(string connection)
        {
            _connection = connection;
        }

        /// <summary>
        /// Получение плана
        /// [mes.ext_ProdPlan = 11 ]
        /// </summary>
        /// <returns></returns>
        public (List<PlanData> plan, List<Order> orders, List<Item> items) GetPlanData()
        {
            using (var connection = new SqlConnection(_connection))
            {
                var multi = connection.QueryMultiple(
                    "mes.ext_ProdPlan", 
                    new { ActionID = 11 },
                    commandType: CommandType.StoredProcedure
                );

                var planData = multi.Read<PlanData>().ToList();
                var orders = multi.Read<Order>().ToList();
                var items = multi.Read<Item>().ToList();

                // Заполняем навигационные свойства
                var orderDict = orders.ToDictionary(o => o.OrderID);
                var itemDict = items.ToDictionary(i => i.ItemID);

                foreach (var plan in planData)
                {
                    if (orderDict.TryGetValue(plan.OrderID, out var order))
                        plan.Order = order;
                    if (itemDict.TryGetValue(plan.ItemID, out var item))
                        plan.Item = item;
                }

                return (planData, orders, items);
            }
        }

    }
}
