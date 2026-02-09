using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000026 RID: 38
	public class OA_Goods_Collect
	{
		// Token: 0x060001E4 RID: 484 RVA: 0x00024FD0 File Offset: 0x000231D0
		public bool Exists(int CollectID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Goods_Collect");
			stringBuilder.Append(" where CollectID=@CollectID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CollectID", SqlDbType.Int, 4)
			};
			array[0].Value = CollectID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00025030 File Offset: 0x00023230
		public int Add(OA_Goods_Collect model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Goods_Collect(");
			stringBuilder.Append("CollectNo,CollectName,CreateUser,UserName,CreateTime,PlanTime,DeptID,DeptName,CollectMarks,TotalCount,TotalPrice,Status,IsCheck,CheckUser,CheckTime,Remark,IsOver,AreaId,AreaPath)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@CollectNo,@CollectName,@CreateUser,@UserName,@CreateTime,@PlanTime,@DeptID,@DeptName,@CollectMarks,@TotalCount,@TotalPrice,@Status,@IsCheck,@CheckUser,@CheckTime,@Remark,@IsOver,@AreaId,@AreaPath)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CollectNo", SqlDbType.VarChar, 20),
				new SqlParameter("@CollectName", SqlDbType.NVarChar, 50),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@PlanTime", SqlDbType.DateTime),
				new SqlParameter("@DeptID", SqlDbType.Int, 4),
				new SqlParameter("@DeptName", SqlDbType.VarChar, 50),
				new SqlParameter("@CollectMarks", SqlDbType.NVarChar, 50),
				new SqlParameter("@TotalCount", SqlDbType.Int, 4),
				new SqlParameter("@TotalPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@Status", SqlDbType.Int, 4),
				new SqlParameter("@IsCheck", SqlDbType.Bit, 1),
				new SqlParameter("@CheckUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CheckTime", SqlDbType.DateTime),
				new SqlParameter("@Remark", SqlDbType.NVarChar, 255),
				new SqlParameter("@IsOver", SqlDbType.Bit, 1),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50)
			};
			array[0].Value = model.CollectNo;
			array[1].Value = model.CollectName;
			array[2].Value = model.CreateUser;
			array[3].Value = model.UserName;
			array[4].Value = model.CreateTime;
			array[5].Value = model.PlanTime;
			array[6].Value = model.DeptID;
			array[7].Value = model.DeptName;
			array[8].Value = model.CollectMarks;
			array[9].Value = model.TotalCount;
			array[10].Value = model.TotalPrice;
			array[11].Value = model.Status;
			array[12].Value = model.IsCheck;
			array[13].Value = model.CheckUser;
			array[14].Value = model.CheckTime;
			array[15].Value = model.Remark;
			array[16].Value = model.IsOver;
			array[17].Value = model.AreaId;
			array[18].Value = model.AreaPath;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0002532C File Offset: 0x0002352C
		public bool Update(OA_Goods_Collect model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Goods_Collect set ");
			stringBuilder.Append("CollectNo=@CollectNo,");
			stringBuilder.Append("CollectName=@CollectName,");
			stringBuilder.Append("CreateUser=@CreateUser,");
			stringBuilder.Append("UserName=@UserName,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("PlanTime=@PlanTime,");
			stringBuilder.Append("DeptID=@DeptID,");
			stringBuilder.Append("DeptName=@DeptName,");
			stringBuilder.Append("CollectMarks=@CollectMarks,");
			stringBuilder.Append("TotalCount=@TotalCount,");
			stringBuilder.Append("TotalPrice=@TotalPrice,");
			stringBuilder.Append("Status=@Status,");
			stringBuilder.Append("IsCheck=@IsCheck,");
			stringBuilder.Append("CheckUser=@CheckUser,");
			stringBuilder.Append("CheckTime=@CheckTime,");
			stringBuilder.Append("Remark=@Remark,");
			stringBuilder.Append("IsOver=@IsOver,");
			stringBuilder.Append("AreaId=@AreaId,");
			stringBuilder.Append("AreaPath=@AreaPath");
			stringBuilder.Append(" where CollectID=@CollectID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CollectNo", SqlDbType.VarChar, 20),
				new SqlParameter("@CollectName", SqlDbType.NVarChar, 50),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@PlanTime", SqlDbType.DateTime),
				new SqlParameter("@DeptID", SqlDbType.Int, 4),
				new SqlParameter("@DeptName", SqlDbType.VarChar, 50),
				new SqlParameter("@CollectMarks", SqlDbType.NVarChar, 50),
				new SqlParameter("@TotalCount", SqlDbType.Int, 4),
				new SqlParameter("@TotalPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@Status", SqlDbType.Int, 4),
				new SqlParameter("@IsCheck", SqlDbType.Bit, 1),
				new SqlParameter("@CheckUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CheckTime", SqlDbType.DateTime),
				new SqlParameter("@Remark", SqlDbType.NVarChar, 255),
				new SqlParameter("@IsOver", SqlDbType.Bit, 1),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50),
				new SqlParameter("@CollectID", SqlDbType.Int, 4)
			};
			array[0].Value = model.CollectNo;
			array[1].Value = model.CollectName;
			array[2].Value = model.CreateUser;
			array[3].Value = model.UserName;
			array[4].Value = model.CreateTime;
			array[5].Value = model.PlanTime;
			array[6].Value = model.DeptID;
			array[7].Value = model.DeptName;
			array[8].Value = model.CollectMarks;
			array[9].Value = model.TotalCount;
			array[10].Value = model.TotalPrice;
			array[11].Value = model.Status;
			array[12].Value = model.IsCheck;
			array[13].Value = model.CheckUser;
			array[14].Value = model.CheckTime;
			array[15].Value = model.Remark;
			array[16].Value = model.IsOver;
			array[17].Value = model.AreaId;
			array[18].Value = model.AreaPath;
			array[19].Value = model.CollectID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00025708 File Offset: 0x00023908
		public bool Delete(int CollectID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Goods_Collect ");
			stringBuilder.Append(" where CollectID=@CollectID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CollectID", SqlDbType.Int, 4)
			};
			array[0].Value = CollectID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00025770 File Offset: 0x00023970
		public bool DeleteList(string CollectIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Goods_Collect ");
			stringBuilder.Append(" where CollectID in (" + CollectIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x000257BC File Offset: 0x000239BC
		public OA_Goods_Collect GetModel(int CollectID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 CollectID,CollectNo,CollectName,CreateUser,UserName,CreateTime,PlanTime,DeptID,DeptName,CollectMarks,TotalCount,TotalPrice,Status,IsCheck,CheckUser,CheckTime,Remark,IsOver,AreaId,AreaPath from OA_Goods_Collect ");
			stringBuilder.Append(" where CollectID=@CollectID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CollectID", SqlDbType.Int, 4)
			};
			array[0].Value = CollectID;
			new OA_Goods_Collect();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0002585C File Offset: 0x00023A5C
		public OA_Goods_Collect DataRowToModel(DataRow row)
		{
			OA_Goods_Collect oa_Goods_Collect = new OA_Goods_Collect();
			if (row != null)
			{
				if (row["CollectID"] != null && row["CollectID"].ToString() != "")
				{
					oa_Goods_Collect.CollectID = int.Parse(row["CollectID"].ToString());
				}
				if (row["CollectNo"] != null)
				{
					oa_Goods_Collect.CollectNo = row["CollectNo"].ToString();
				}
				if (row["CollectName"] != null)
				{
					oa_Goods_Collect.CollectName = row["CollectName"].ToString();
				}
				if (row["CreateUser"] != null && row["CreateUser"].ToString() != "")
				{
					oa_Goods_Collect.CreateUser = new Guid(row["CreateUser"].ToString());
				}
				if (row["UserName"] != null)
				{
					oa_Goods_Collect.UserName = row["UserName"].ToString();
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_Goods_Collect.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["PlanTime"] != null && row["PlanTime"].ToString() != "")
				{
					oa_Goods_Collect.PlanTime = new DateTime?(DateTime.Parse(row["PlanTime"].ToString()));
				}
				if (row["DeptID"] != null && row["DeptID"].ToString() != "")
				{
					oa_Goods_Collect.DeptID = new int?(int.Parse(row["DeptID"].ToString()));
				}
				if (row["DeptName"] != null)
				{
					oa_Goods_Collect.DeptName = row["DeptName"].ToString();
				}
				if (row["CollectMarks"] != null)
				{
					oa_Goods_Collect.CollectMarks = row["CollectMarks"].ToString();
				}
				if (row["TotalCount"] != null && row["TotalCount"].ToString() != "")
				{
					oa_Goods_Collect.TotalCount = new int?(int.Parse(row["TotalCount"].ToString()));
				}
				if (row["TotalPrice"] != null && row["TotalPrice"].ToString() != "")
				{
					oa_Goods_Collect.TotalPrice = new decimal?(decimal.Parse(row["TotalPrice"].ToString()));
				}
				if (row["Status"] != null && row["Status"].ToString() != "")
				{
					oa_Goods_Collect.Status = new int?(int.Parse(row["Status"].ToString()));
				}
				if (row["IsCheck"] != null && row["IsCheck"].ToString() != "")
				{
					if (row["IsCheck"].ToString() == "1" || row["IsCheck"].ToString().ToLower() == "true")
					{
						oa_Goods_Collect.IsCheck = true;
					}
					else
					{
						oa_Goods_Collect.IsCheck = false;
					}
				}
				if (row["CheckUser"] != null && row["CheckUser"].ToString() != "")
				{
					oa_Goods_Collect.CheckUser = new Guid(row["CheckUser"].ToString());
				}
				if (row["CheckTime"] != null && row["CheckTime"].ToString() != "")
				{
					oa_Goods_Collect.CheckTime = new DateTime?(DateTime.Parse(row["CheckTime"].ToString()));
				}
				if (row["Remark"] != null)
				{
					oa_Goods_Collect.Remark = row["Remark"].ToString();
				}
				if (row["IsOver"] != null && row["IsOver"].ToString() != "")
				{
					if (row["IsOver"].ToString() == "1" || row["IsOver"].ToString().ToLower() == "true")
					{
						oa_Goods_Collect.IsOver = true;
					}
					else
					{
						oa_Goods_Collect.IsOver = false;
					}
				}
				if (row["AreaId"] != null && row["AreaId"].ToString() != "")
				{
					oa_Goods_Collect.AreaId = new int?(int.Parse(row["AreaId"].ToString()));
				}
				if (row["AreaPath"] != null)
				{
					oa_Goods_Collect.AreaPath = row["AreaPath"].ToString();
				}
			}
			return oa_Goods_Collect;
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00025D6C File Offset: 0x00023F6C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select CollectID,CollectNo,CollectName,CreateUser,UserName,CreateTime,PlanTime,DeptID,DeptName,CollectMarks,TotalCount,TotalPrice,Status,IsCheck,CheckUser,CheckTime,Remark,IsOver,AreaId,AreaPath ");
			stringBuilder.Append(" FROM OA_Goods_Collect ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00025DC8 File Offset: 0x00023FC8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" CollectID,CollectNo,CollectName,CreateUser,UserName,CreateTime,PlanTime,DeptID,DeptName,CollectMarks,TotalCount,TotalPrice,Status,IsCheck,CheckUser,CheckTime,Remark,IsOver,AreaId,AreaPath ");
			stringBuilder.Append(" FROM OA_Goods_Collect ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001ED RID: 493 RVA: 0x00025E60 File Offset: 0x00024060
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Goods_Collect ");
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

		// Token: 0x060001EE RID: 494 RVA: 0x00025EBC File Offset: 0x000240BC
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
				stringBuilder.Append("order by T.CollectID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_Goods_Collect T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00025F70 File Offset: 0x00024170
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
							if (!(p == "2"))
							{
								if (p == "3")
								{
									if (color)
									{
										result = "<font color=blue>出库中</font>";
									}
									else
									{
										result = "出库中";
									}
								}
							}
							else if (color)
							{
								result = "<font color=green>已结束</font>";
							}
							else
							{
								result = "已结束";
							}
						}
						else if (color)
						{
							result = "<font color=blue>领用中</font>";
						}
						else
						{
							result = "领用中";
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

		// Token: 0x060001F0 RID: 496 RVA: 0x0002602C File Offset: 0x0002422C
		public void DeleteCollectInfos(int p)
		{
			OA_Goods_Collect model = this.GetModel(p);
			OA_Goods_CollectInfos oa_Goods_CollectInfos = new OA_Goods_CollectInfos();
			string text = "";
			foreach (object obj in oa_Goods_CollectInfos.GetList("CollectNo='" + model.CollectNo + "'").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				text = text + dataRow["CollectInfoID"].ToString() + ",";
			}
			if (text.Length > 0)
			{
				text = text.Remove(text.Length - 1);
			}
			oa_Goods_CollectInfos.DeleteList(text);
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x000260FC File Offset: 0x000242FC
		public void SetOver(int p)
		{
			OA_Goods_Collect model = this.GetModel(p);
			if (model != null)
			{
				model.Status = new int?(2);
				this.Update(model);
			}
		}
	}
}
