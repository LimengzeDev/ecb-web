using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x0200002D RID: 45
	public class OA_Goods_StorageOrder
	{
		// Token: 0x06000241 RID: 577 RVA: 0x0002AE80 File Offset: 0x00029080
		public bool Exists(int StorageOrderID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Goods_StorageOrder");
			stringBuilder.Append(" where StorageOrderID=@StorageOrderID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StorageOrderID", SqlDbType.Int, 4)
			};
			array[0].Value = StorageOrderID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0002AEE0 File Offset: 0x000290E0
		public int Add(OA_Goods_StorageOrder model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Goods_StorageOrder(");
			stringBuilder.Append("StorOrderNo,StorOrderName,StorageType,CreateUser,UserName,CreateTime,PlanTime,DeptID,DeptName,StorOrderMarks,TotalCount,TotalPrice,Status,IsCheck,CheckUser,CheckTime,Remark,IsOver,FromApplyID,FromCollectID,FromRepairID,AreaId,AreaPath)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@StorOrderNo,@StorOrderName,@StorageType,@CreateUser,@UserName,@CreateTime,@PlanTime,@DeptID,@DeptName,@StorOrderMarks,@TotalCount,@TotalPrice,@Status,@IsCheck,@CheckUser,@CheckTime,@Remark,@IsOver,@FromApplyID,@FromCollectID,@FromRepairID,@AreaId,@AreaPath)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StorOrderNo", SqlDbType.VarChar, 20),
				new SqlParameter("@StorOrderName", SqlDbType.NVarChar, 50),
				new SqlParameter("@StorageType", SqlDbType.Int, 4),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@PlanTime", SqlDbType.DateTime),
				new SqlParameter("@DeptID", SqlDbType.Int, 4),
				new SqlParameter("@DeptName", SqlDbType.VarChar, 50),
				new SqlParameter("@StorOrderMarks", SqlDbType.NVarChar, 50),
				new SqlParameter("@TotalCount", SqlDbType.Int, 4),
				new SqlParameter("@TotalPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@Status", SqlDbType.Int, 4),
				new SqlParameter("@IsCheck", SqlDbType.Bit, 1),
				new SqlParameter("@CheckUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CheckTime", SqlDbType.DateTime),
				new SqlParameter("@Remark", SqlDbType.NVarChar, 255),
				new SqlParameter("@IsOver", SqlDbType.Bit, 1),
				new SqlParameter("@FromApplyID", SqlDbType.Int, 4),
				new SqlParameter("@FromCollectID", SqlDbType.Int, 4),
				new SqlParameter("@FromRepairID", SqlDbType.Int, 4),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50)
			};
			array[0].Value = model.StorOrderNo;
			array[1].Value = model.StorOrderName;
			array[2].Value = model.StorageType;
			array[3].Value = model.CreateUser;
			array[4].Value = model.UserName;
			array[5].Value = model.CreateTime;
			array[6].Value = model.PlanTime;
			array[7].Value = model.DeptID;
			array[8].Value = model.DeptName;
			array[9].Value = model.StorOrderMarks;
			array[10].Value = model.TotalCount;
			array[11].Value = model.TotalPrice;
			array[12].Value = model.Status;
			array[13].Value = model.IsCheck;
			array[14].Value = model.CheckUser;
			array[15].Value = model.CheckTime;
			array[16].Value = model.Remark;
			array[17].Value = model.IsOver;
			array[18].Value = model.FromApplyID;
			array[19].Value = model.FromCollectID;
			array[20].Value = model.FromRepairID;
			array[21].Value = model.AreaId;
			array[22].Value = model.AreaPath;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0002B26C File Offset: 0x0002946C
		public bool Update(OA_Goods_StorageOrder model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Goods_StorageOrder set ");
			stringBuilder.Append("StorOrderNo=@StorOrderNo,");
			stringBuilder.Append("StorOrderName=@StorOrderName,");
			stringBuilder.Append("StorageType=@StorageType,");
			stringBuilder.Append("CreateUser=@CreateUser,");
			stringBuilder.Append("UserName=@UserName,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("PlanTime=@PlanTime,");
			stringBuilder.Append("DeptID=@DeptID,");
			stringBuilder.Append("DeptName=@DeptName,");
			stringBuilder.Append("StorOrderMarks=@StorOrderMarks,");
			stringBuilder.Append("TotalCount=@TotalCount,");
			stringBuilder.Append("TotalPrice=@TotalPrice,");
			stringBuilder.Append("Status=@Status,");
			stringBuilder.Append("IsCheck=@IsCheck,");
			stringBuilder.Append("CheckUser=@CheckUser,");
			stringBuilder.Append("CheckTime=@CheckTime,");
			stringBuilder.Append("Remark=@Remark,");
			stringBuilder.Append("IsOver=@IsOver,");
			stringBuilder.Append("FromApplyID=@FromApplyID,");
			stringBuilder.Append("FromCollectID=@FromCollectID,");
			stringBuilder.Append("FromRepairID=@FromRepairID,");
			stringBuilder.Append("AreaId=@AreaId,");
			stringBuilder.Append("AreaPath=@AreaPath");
			stringBuilder.Append(" where StorageOrderID=@StorageOrderID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StorOrderNo", SqlDbType.VarChar, 20),
				new SqlParameter("@StorOrderName", SqlDbType.NVarChar, 50),
				new SqlParameter("@StorageType", SqlDbType.Int, 4),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@PlanTime", SqlDbType.DateTime),
				new SqlParameter("@DeptID", SqlDbType.Int, 4),
				new SqlParameter("@DeptName", SqlDbType.VarChar, 50),
				new SqlParameter("@StorOrderMarks", SqlDbType.NVarChar, 50),
				new SqlParameter("@TotalCount", SqlDbType.Int, 4),
				new SqlParameter("@TotalPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@Status", SqlDbType.Int, 4),
				new SqlParameter("@IsCheck", SqlDbType.Bit, 1),
				new SqlParameter("@CheckUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CheckTime", SqlDbType.DateTime),
				new SqlParameter("@Remark", SqlDbType.NVarChar, 255),
				new SqlParameter("@IsOver", SqlDbType.Bit, 1),
				new SqlParameter("@FromApplyID", SqlDbType.Int, 4),
				new SqlParameter("@FromCollectID", SqlDbType.Int, 4),
				new SqlParameter("@FromRepairID", SqlDbType.Int, 4),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50),
				new SqlParameter("@StorageOrderID", SqlDbType.Int, 4)
			};
			array[0].Value = model.StorOrderNo;
			array[1].Value = model.StorOrderName;
			array[2].Value = model.StorageType;
			array[3].Value = model.CreateUser;
			array[4].Value = model.UserName;
			array[5].Value = model.CreateTime;
			array[6].Value = model.PlanTime;
			array[7].Value = model.DeptID;
			array[8].Value = model.DeptName;
			array[9].Value = model.StorOrderMarks;
			array[10].Value = model.TotalCount;
			array[11].Value = model.TotalPrice;
			array[12].Value = model.Status;
			array[13].Value = model.IsCheck;
			array[14].Value = model.CheckUser;
			array[15].Value = model.CheckTime;
			array[16].Value = model.Remark;
			array[17].Value = model.IsOver;
			array[18].Value = model.FromApplyID;
			array[19].Value = model.FromCollectID;
			array[20].Value = model.FromRepairID;
			array[21].Value = model.AreaId;
			array[22].Value = model.AreaPath;
			array[23].Value = model.StorageOrderID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0002B708 File Offset: 0x00029908
		public bool Delete(int StorageOrderID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Goods_StorageOrder ");
			stringBuilder.Append(" where StorageOrderID=@StorageOrderID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StorageOrderID", SqlDbType.Int, 4)
			};
			array[0].Value = StorageOrderID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0002B770 File Offset: 0x00029970
		public bool DeleteList(string StorageOrderIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Goods_StorageOrder ");
			stringBuilder.Append(" where StorageOrderID in (" + StorageOrderIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0002B7BC File Offset: 0x000299BC
		public OA_Goods_StorageOrder GetModel(int StorageOrderID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 StorageOrderID,StorOrderNo,StorOrderName,StorageType,CreateUser,UserName,CreateTime,PlanTime,DeptID,DeptName,StorOrderMarks,TotalCount,TotalPrice,Status,IsCheck,CheckUser,CheckTime,Remark,IsOver,FromApplyID,FromCollectID,FromRepairID,AreaId,AreaPath from OA_Goods_StorageOrder ");
			stringBuilder.Append(" where StorageOrderID=@StorageOrderID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StorageOrderID", SqlDbType.Int, 4)
			};
			array[0].Value = StorageOrderID;
			new OA_Goods_StorageOrder();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0002B85C File Offset: 0x00029A5C
		public OA_Goods_StorageOrder DataRowToModel(DataRow row)
		{
			OA_Goods_StorageOrder oa_Goods_StorageOrder = new OA_Goods_StorageOrder();
			if (row != null)
			{
				if (row["StorageOrderID"] != null && row["StorageOrderID"].ToString() != "")
				{
					oa_Goods_StorageOrder.StorageOrderID = int.Parse(row["StorageOrderID"].ToString());
				}
				if (row["StorOrderNo"] != null)
				{
					oa_Goods_StorageOrder.StorOrderNo = row["StorOrderNo"].ToString();
				}
				if (row["StorOrderName"] != null)
				{
					oa_Goods_StorageOrder.StorOrderName = row["StorOrderName"].ToString();
				}
				if (row["StorageType"] != null && row["StorageType"].ToString() != "")
				{
					oa_Goods_StorageOrder.StorageType = new int?(int.Parse(row["StorageType"].ToString()));
				}
				if (row["CreateUser"] != null && row["CreateUser"].ToString() != "")
				{
					oa_Goods_StorageOrder.CreateUser = new Guid(row["CreateUser"].ToString());
				}
				if (row["UserName"] != null)
				{
					oa_Goods_StorageOrder.UserName = row["UserName"].ToString();
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_Goods_StorageOrder.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["PlanTime"] != null && row["PlanTime"].ToString() != "")
				{
					oa_Goods_StorageOrder.PlanTime = new DateTime?(DateTime.Parse(row["PlanTime"].ToString()));
				}
				if (row["DeptID"] != null && row["DeptID"].ToString() != "")
				{
					oa_Goods_StorageOrder.DeptID = new int?(int.Parse(row["DeptID"].ToString()));
				}
				if (row["DeptName"] != null)
				{
					oa_Goods_StorageOrder.DeptName = row["DeptName"].ToString();
				}
				if (row["StorOrderMarks"] != null)
				{
					oa_Goods_StorageOrder.StorOrderMarks = row["StorOrderMarks"].ToString();
				}
				if (row["TotalCount"] != null && row["TotalCount"].ToString() != "")
				{
					oa_Goods_StorageOrder.TotalCount = new int?(int.Parse(row["TotalCount"].ToString()));
				}
				if (row["TotalPrice"] != null && row["TotalPrice"].ToString() != "")
				{
					oa_Goods_StorageOrder.TotalPrice = new decimal?(decimal.Parse(row["TotalPrice"].ToString()));
				}
				if (row["Status"] != null && row["Status"].ToString() != "")
				{
					oa_Goods_StorageOrder.Status = new int?(int.Parse(row["Status"].ToString()));
				}
				if (row["IsCheck"] != null && row["IsCheck"].ToString() != "")
				{
					if (row["IsCheck"].ToString() == "1" || row["IsCheck"].ToString().ToLower() == "true")
					{
						oa_Goods_StorageOrder.IsCheck = true;
					}
					else
					{
						oa_Goods_StorageOrder.IsCheck = false;
					}
				}
				if (row["CheckUser"] != null && row["CheckUser"].ToString() != "")
				{
					oa_Goods_StorageOrder.CheckUser = new Guid(row["CheckUser"].ToString());
				}
				if (row["CheckTime"] != null && row["CheckTime"].ToString() != "")
				{
					oa_Goods_StorageOrder.CheckTime = new DateTime?(DateTime.Parse(row["CheckTime"].ToString()));
				}
				if (row["Remark"] != null)
				{
					oa_Goods_StorageOrder.Remark = row["Remark"].ToString();
				}
				if (row["IsOver"] != null && row["IsOver"].ToString() != "")
				{
					if (row["IsOver"].ToString() == "1" || row["IsOver"].ToString().ToLower() == "true")
					{
						oa_Goods_StorageOrder.IsOver = true;
					}
					else
					{
						oa_Goods_StorageOrder.IsOver = false;
					}
				}
				if (row["FromApplyID"] != null && row["FromApplyID"].ToString() != "")
				{
					oa_Goods_StorageOrder.FromApplyID = new int?(int.Parse(row["FromApplyID"].ToString()));
				}
				if (row["FromCollectID"] != null && row["FromCollectID"].ToString() != "")
				{
					oa_Goods_StorageOrder.FromCollectID = new int?(int.Parse(row["FromCollectID"].ToString()));
				}
				if (row["FromRepairID"] != null && row["FromRepairID"].ToString() != "")
				{
					oa_Goods_StorageOrder.FromRepairID = new int?(int.Parse(row["FromRepairID"].ToString()));
				}
				if (row["AreaId"] != null && row["AreaId"].ToString() != "")
				{
					oa_Goods_StorageOrder.AreaId = new int?(int.Parse(row["AreaId"].ToString()));
				}
				if (row["AreaPath"] != null)
				{
					oa_Goods_StorageOrder.AreaPath = row["AreaPath"].ToString();
				}
			}
			return oa_Goods_StorageOrder;
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0002BE90 File Offset: 0x0002A090
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select StorageOrderID,StorOrderNo,StorOrderName,StorageType,CreateUser,UserName,CreateTime,PlanTime,DeptID,DeptName,StorOrderMarks,TotalCount,TotalPrice,Status,IsCheck,CheckUser,CheckTime,Remark,IsOver,FromApplyID,FromCollectID,FromRepairID,AreaId,AreaPath ");
			stringBuilder.Append(" FROM OA_Goods_StorageOrder ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0002BEEC File Offset: 0x0002A0EC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" StorageOrderID,StorOrderNo,StorOrderName,StorageType,CreateUser,UserName,CreateTime,PlanTime,DeptID,DeptName,StorOrderMarks,TotalCount,TotalPrice,Status,IsCheck,CheckUser,CheckTime,Remark,IsOver,FromApplyID,FromCollectID,FromRepairID,AreaId,AreaPath ");
			stringBuilder.Append(" FROM OA_Goods_StorageOrder ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0002BF84 File Offset: 0x0002A184
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Goods_StorageOrder ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0002BFE0 File Offset: 0x0002A1E0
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
				stringBuilder.Append("order by T.StorageOrderID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_Goods_StorageOrder T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0002C094 File Offset: 0x0002A294
		public string GetStatus(string p, bool color)
		{
			string result = "";
			if (p != null)
			{
				if (!(p == "-1"))
				{
					if (!(p == "0"))
					{
						if (!(p == "1"))
						{
							if (p == "2")
							{
								if (color)
								{
									result = "<font color=green>已完成</font>";
								}
								else
								{
									result = "已完成";
								}
							}
						}
						else if (color)
						{
							result = "<font color=blue>已审核</font>";
						}
						else
						{
							result = "已审核";
						}
					}
					else if (color)
					{
						result = "<font color=black>审核中</font>";
					}
					else
					{
						result = "审核中";
					}
				}
				else if (color)
				{
					result = "<font color=red>已拒绝</font>";
				}
				else
				{
					result = "已拒绝";
				}
			}
			return result;
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0002C130 File Offset: 0x0002A330
		public string GetOrderType(string p)
		{
			string result = "";
			if (p != null)
			{
				if (!(p == "1"))
				{
					if (p == "2")
					{
						result = "出库";
					}
				}
				else
				{
					result = "入库";
				}
			}
			return result;
		}
	}
}
