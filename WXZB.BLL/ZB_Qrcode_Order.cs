using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WXZB.Model;
using YunEdu.BLL;
using YunEdu.DBUtility;

namespace WXZB.BLL
{
	// Token: 0x02000012 RID: 18
	public class ZB_Qrcode_Order
	{
		// Token: 0x060000ED RID: 237 RVA: 0x00011F24 File Offset: 0x00010124
		public bool Exists(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ZB_Qrcode_Order");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00011F8C File Offset: 0x0001018C
		public bool Add(ZB_Qrcode_Order model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ZB_Qrcode_Order(");
			stringBuilder.Append("id,ColumnId,ColumnPath,OrderNo,Out_trade_no,ProjectId,UserId,OrderTime,Price,Total,Count,OrderStatus,ExpressType,ExpressNo,QrCodeType)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@id,@ColumnId,@ColumnPath,@OrderNo,@Out_trade_no,@ProjectId,@UserId,@OrderTime,@Price,@Total,@Count,@OrderStatus,@ExpressType,@ExpressNo,@QrCodeType)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@OrderNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@Out_trade_no", SqlDbType.NVarChar, 150),
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@OrderTime", SqlDbType.DateTime),
				new SqlParameter("@Price", SqlDbType.Decimal, 9),
				new SqlParameter("@Total", SqlDbType.Decimal, 9),
				new SqlParameter("@Count", SqlDbType.Int, 4),
				new SqlParameter("@OrderStatus", SqlDbType.NVarChar, 1),
				new SqlParameter("@ExpressType", SqlDbType.NVarChar, 1),
				new SqlParameter("@ExpressNo", SqlDbType.NVarChar, 30),
				new SqlParameter("@QrCodeType", SqlDbType.NVarChar, 1)
			};
			array[0].Value = model.id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.OrderNo;
			array[4].Value = model.Out_trade_no;
			array[5].Value = model.ProjectId;
			array[6].Value = model.UserId;
			array[7].Value = model.OrderTime;
			array[8].Value = model.Price;
			array[9].Value = model.Total;
			array[10].Value = model.Count;
			array[11].Value = model.OrderStatus;
			array[12].Value = model.ExpressType;
			array[13].Value = model.ExpressNo;
			array[14].Value = model.QrCodeType;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x0001221C File Offset: 0x0001041C
		public bool Update(ZB_Qrcode_Order model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ZB_Qrcode_Order set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("OrderNo=@OrderNo,");
			stringBuilder.Append("Out_trade_no=@Out_trade_no,");
			stringBuilder.Append("ProjectId=@ProjectId,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("OrderTime=@OrderTime,");
			stringBuilder.Append("Price=@Price,");
			stringBuilder.Append("Total=@Total,");
			stringBuilder.Append("Count=@Count,");
			stringBuilder.Append("OrderStatus=@OrderStatus,");
			stringBuilder.Append("ExpressType=@ExpressType,");
			stringBuilder.Append("ExpressNo=@ExpressNo,");
			stringBuilder.Append("QrCodeType=@QrCodeType");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@OrderNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@Out_trade_no", SqlDbType.NVarChar, 150),
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@OrderTime", SqlDbType.DateTime),
				new SqlParameter("@Price", SqlDbType.Decimal, 9),
				new SqlParameter("@Total", SqlDbType.Decimal, 9),
				new SqlParameter("@Count", SqlDbType.Int, 4),
				new SqlParameter("@OrderStatus", SqlDbType.NVarChar, 1),
				new SqlParameter("@ExpressType", SqlDbType.NVarChar, 1),
				new SqlParameter("@ExpressNo", SqlDbType.NVarChar, 30),
				new SqlParameter("@QrCodeType", SqlDbType.NVarChar, 1),
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.OrderNo;
			array[3].Value = model.Out_trade_no;
			array[4].Value = model.ProjectId;
			array[5].Value = model.UserId;
			array[6].Value = model.OrderTime;
			array[7].Value = model.Price;
			array[8].Value = model.Total;
			array[9].Value = model.Count;
			array[10].Value = model.OrderStatus;
			array[11].Value = model.ExpressType;
			array[12].Value = model.ExpressNo;
			array[13].Value = model.QrCodeType;
			array[14].Value = model.id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0001253C File Offset: 0x0001073C
		public bool Delete(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_Qrcode_Order ");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x000125BC File Offset: 0x000107BC
		public bool DeleteList(string idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_Qrcode_Order ");
			stringBuilder.Append(" where id in (" + idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00012618 File Offset: 0x00010818
		public ZB_Qrcode_Order GetModel(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 id,ColumnId,ColumnPath,OrderNo,Out_trade_no,ProjectId,UserId,OrderTime,Price,Total,Count,OrderStatus,ExpressType,ExpressNo,QrCodeType from ZB_Qrcode_Order ");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			ZB_Qrcode_Order zb_Qrcode_Order = new ZB_Qrcode_Order();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_Qrcode_Order result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x000126D0 File Offset: 0x000108D0
		public ZB_Qrcode_Order DataRowToModel(DataRow row)
		{
			ZB_Qrcode_Order zb_Qrcode_Order = new ZB_Qrcode_Order();
			if (row != null)
			{
				if (row["id"] != null && row["id"].ToString() != "")
				{
					zb_Qrcode_Order.id = new Guid(row["id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					zb_Qrcode_Order.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					zb_Qrcode_Order.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["OrderNo"] != null)
				{
					zb_Qrcode_Order.OrderNo = row["OrderNo"].ToString();
				}
				if (row["Out_trade_no"] != null)
				{
					zb_Qrcode_Order.Out_trade_no = row["Out_trade_no"].ToString();
				}
				if (row["ProjectId"] != null && row["ProjectId"].ToString() != "")
				{
					zb_Qrcode_Order.ProjectId = new Guid(row["ProjectId"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					zb_Qrcode_Order.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["OrderTime"] != null && row["OrderTime"].ToString() != "")
				{
					zb_Qrcode_Order.OrderTime = new DateTime?(DateTime.Parse(row["OrderTime"].ToString()));
				}
				if (row["Price"] != null && row["Price"].ToString() != "")
				{
					zb_Qrcode_Order.Price = new decimal?(decimal.Parse(row["Price"].ToString()));
				}
				if (row["Total"] != null && row["Total"].ToString() != "")
				{
					zb_Qrcode_Order.Total = new decimal?(decimal.Parse(row["Total"].ToString()));
				}
				if (row["Count"] != null && row["Count"].ToString() != "")
				{
					zb_Qrcode_Order.Count = new int?(int.Parse(row["Count"].ToString()));
				}
				if (row["OrderStatus"] != null)
				{
					zb_Qrcode_Order.OrderStatus = row["OrderStatus"].ToString();
				}
				if (row["ExpressType"] != null)
				{
					zb_Qrcode_Order.ExpressType = row["ExpressType"].ToString();
				}
				if (row["ExpressNo"] != null)
				{
					zb_Qrcode_Order.ExpressNo = row["ExpressNo"].ToString();
				}
				if (row["QrCodeType"] != null)
				{
					zb_Qrcode_Order.QrCodeType = row["QrCodeType"].ToString();
				}
			}
			return zb_Qrcode_Order;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00012AB8 File Offset: 0x00010CB8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select id,ColumnId,ColumnPath,OrderNo,Out_trade_no,ProjectId,UserId,OrderTime,Price,Total,Count,OrderStatus,ExpressType,ExpressNo,QrCodeType ");
			stringBuilder.Append(" FROM ZB_Qrcode_Order ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00012B20 File Offset: 0x00010D20
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" id,ColumnId,ColumnPath,OrderNo,Out_trade_no,ProjectId,UserId,OrderTime,Price,Total,Count,OrderStatus,ExpressType,ExpressNo,QrCodeType ");
			stringBuilder.Append(" FROM ZB_Qrcode_Order ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00012BCC File Offset: 0x00010DCC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ZB_Qrcode_Order ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00012C40 File Offset: 0x00010E40
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ZB_Qrcode_Order T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00012D04 File Offset: 0x00010F04
		public ZB_Qrcode_Order GetModel(string orderNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select top 1 id,ColumnId,ColumnPath,OrderNo,Out_trade_no,ProjectId,UserId,OrderTime,Price,Total,Count,OrderStatus,ExpressType,ExpressNo,QrCodeType from ZB_Qrcode_Order ");
			stringBuilder.Append(" where OrderNo=@OrderNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@OrderNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = orderNo;
			ZB_Qrcode_Order zb_Qrcode_Order = new ZB_Qrcode_Order();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_Qrcode_Order result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00012DB8 File Offset: 0x00010FB8
		public void ProcessOrder(string order_no, string paytype, string payaccount, string out_trade_no, string paystatus, bool ischarge)
		{
			ZB_Qrcode_Order model = this.GetModel(order_no);
			aspnet_Users aspnet_Users = new aspnet_Users();
			if (model != null && model.OrderStatus == 0.ToString())
			{
				this.SetOrderEnd(new Dictionary<string, object>
				{
					{
						"OrderId",
						model.id
					},
					{
						"Out_trade_no",
						out_trade_no
					},
					{
						"ColumnId",
						model.ColumnId
					},
					{
						"ColumnPath",
						model.ColumnPath
					},
					{
						"OrderNo",
						model.OrderNo
					},
					{
						"UserId",
						model.UserId
					},
					{
						"UserCName",
						aspnet_Users.GetCName(model.UserId)
					},
					{
						"Amount",
						model.Total
					},
					{
						"PayType",
						paytype
					},
					{
						"PayAccount",
						payaccount
					},
					{
						"PayStatus",
						paystatus
					},
					{
						"PayTime",
						DateTime.Now
					},
					{
						"IsCharge",
						ischarge
					},
					{
						"Status",
						1.ToString()
					}
				});
			}
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00012F18 File Offset: 0x00011118
		private void SetOrderEnd(Dictionary<string, object> data)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@OrderId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Out_trade_no", SqlDbType.NVarChar, 150),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@OrderNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserCName", SqlDbType.NVarChar, 50),
				new SqlParameter("@Amount", SqlDbType.Decimal, 9),
				new SqlParameter("@PayType", SqlDbType.NVarChar, 1),
				new SqlParameter("@PayAccount", SqlDbType.NVarChar, 100),
				new SqlParameter("@PayStatus", SqlDbType.NVarChar, 20),
				new SqlParameter("@PayTime", SqlDbType.DateTime),
				new SqlParameter("@IsCharge", SqlDbType.Bit, 1),
				new SqlParameter("@Status", SqlDbType.NVarChar, 1)
			};
			array[0].Value = data["OrderId"];
			array[1].Value = data["Out_trade_no"];
			array[2].Value = data["ColumnId"];
			array[3].Value = data["ColumnPath"];
			array[4].Value = data["OrderNo"];
			array[5].Value = data["UserId"];
			array[6].Value = data["UserCName"];
			array[7].Value = data["Amount"];
			array[8].Value = data["PayType"];
			array[9].Value = data["PayAccount"];
			array[10].Value = data["PayStatus"];
			array[11].Value = data["PayTime"];
			array[12].Value = data["IsCharge"];
			array[13].Value = data["Status"];
			int num;
			DbHelperSQL.RunProcedure("UP_ProcessQRCodeOrder", array, out num, null);
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00013148 File Offset: 0x00011348
		public bool ExistsByProjectId(Guid ProjectId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ZB_Qrcode_Order");
			stringBuilder.Append(" where ProjectId=@ProjectId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ProjectId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}
	}
}
