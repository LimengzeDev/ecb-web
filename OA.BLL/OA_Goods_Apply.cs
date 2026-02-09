using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000024 RID: 36
	public class OA_Goods_Apply
	{
		// Token: 0x060001C8 RID: 456 RVA: 0x00023564 File Offset: 0x00021764
		public bool Exists(int ApplyID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Goods_Apply");
			stringBuilder.Append(" where ApplyID=@ApplyID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplyID", SqlDbType.Int, 4)
			};
			array[0].Value = ApplyID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x000235C4 File Offset: 0x000217C4
		public int Add(OA_Goods_Apply model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Goods_Apply(");
			stringBuilder.Append("ApplyNo,ApplyName,CreateUser,UserName,CreateTime,PlanTime,DeptID,DeptName,ApplyMarks,TotalCount,TotalPrice,Status,IsCheck,CheckUser,CheckTime,Remark,IsOver,AreaId,AreaPath)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ApplyNo,@ApplyName,@CreateUser,@UserName,@CreateTime,@PlanTime,@DeptID,@DeptName,@ApplyMarks,@TotalCount,@TotalPrice,@Status,@IsCheck,@CheckUser,@CheckTime,@Remark,@IsOver,@AreaId,@AreaPath)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplyNo", SqlDbType.VarChar, 20),
				new SqlParameter("@ApplyName", SqlDbType.NVarChar, 50),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@PlanTime", SqlDbType.DateTime),
				new SqlParameter("@DeptID", SqlDbType.Int, 4),
				new SqlParameter("@DeptName", SqlDbType.VarChar, 50),
				new SqlParameter("@ApplyMarks", SqlDbType.NVarChar, 50),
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
			array[0].Value = model.ApplyNo;
			array[1].Value = model.ApplyName;
			array[2].Value = model.CreateUser;
			array[3].Value = model.UserName;
			array[4].Value = model.CreateTime;
			array[5].Value = model.PlanTime;
			array[6].Value = model.DeptID;
			array[7].Value = model.DeptName;
			array[8].Value = model.ApplyMarks;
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

		// Token: 0x060001CA RID: 458 RVA: 0x000238C0 File Offset: 0x00021AC0
		public bool Update(OA_Goods_Apply model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Goods_Apply set ");
			stringBuilder.Append("ApplyName=@ApplyName,");
			stringBuilder.Append("CreateUser=@CreateUser,");
			stringBuilder.Append("UserName=@UserName,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("PlanTime=@PlanTime,");
			stringBuilder.Append("DeptID=@DeptID,");
			stringBuilder.Append("DeptName=@DeptName,");
			stringBuilder.Append("ApplyMarks=@ApplyMarks,");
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
			stringBuilder.Append(" where ApplyID=@ApplyID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplyName", SqlDbType.NVarChar, 50),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@PlanTime", SqlDbType.DateTime),
				new SqlParameter("@DeptID", SqlDbType.Int, 4),
				new SqlParameter("@DeptName", SqlDbType.VarChar, 50),
				new SqlParameter("@ApplyMarks", SqlDbType.NVarChar, 50),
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
				new SqlParameter("@ApplyID", SqlDbType.Int, 4),
				new SqlParameter("@ApplyNo", SqlDbType.VarChar, 20)
			};
			array[0].Value = model.ApplyName;
			array[1].Value = model.CreateUser;
			array[2].Value = model.UserName;
			array[3].Value = model.CreateTime;
			array[4].Value = model.PlanTime;
			array[5].Value = model.DeptID;
			array[6].Value = model.DeptName;
			array[7].Value = model.ApplyMarks;
			array[8].Value = model.TotalCount;
			array[9].Value = model.TotalPrice;
			array[10].Value = model.Status;
			array[11].Value = model.IsCheck;
			array[12].Value = model.CheckUser;
			array[13].Value = model.CheckTime;
			array[14].Value = model.Remark;
			array[15].Value = model.IsOver;
			array[16].Value = model.AreaId;
			array[17].Value = model.AreaPath;
			array[18].Value = model.ApplyID;
			array[19].Value = model.ApplyNo;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00023C90 File Offset: 0x00021E90
		public bool Delete(int ApplyID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Goods_Apply ");
			stringBuilder.Append(" where ApplyID=@ApplyID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplyID", SqlDbType.Int, 4)
			};
			array[0].Value = ApplyID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00023CF8 File Offset: 0x00021EF8
		public bool DeleteList(string ApplyIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Goods_Apply ");
			stringBuilder.Append(" where ApplyID in (" + ApplyIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00023D44 File Offset: 0x00021F44
		public OA_Goods_Apply GetModel(int ApplyID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ApplyID,ApplyNo,ApplyName,CreateUser,UserName,CreateTime,PlanTime,DeptID,DeptName,ApplyMarks,TotalCount,TotalPrice,Status,IsCheck,CheckUser,CheckTime,Remark,IsOver,AreaId,AreaPath from OA_Goods_Apply ");
			stringBuilder.Append(" where ApplyID=@ApplyID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplyID", SqlDbType.Int, 4)
			};
			array[0].Value = ApplyID;
			new OA_Goods_Apply();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060001CE RID: 462 RVA: 0x00023DE4 File Offset: 0x00021FE4
		public OA_Goods_Apply DataRowToModel(DataRow row)
		{
			OA_Goods_Apply oa_Goods_Apply = new OA_Goods_Apply();
			if (row != null)
			{
				if (row["ApplyID"] != null && row["ApplyID"].ToString() != "")
				{
					oa_Goods_Apply.ApplyID = int.Parse(row["ApplyID"].ToString());
				}
				if (row["ApplyNo"] != null)
				{
					oa_Goods_Apply.ApplyNo = row["ApplyNo"].ToString();
				}
				if (row["ApplyName"] != null)
				{
					oa_Goods_Apply.ApplyName = row["ApplyName"].ToString();
				}
				if (row["CreateUser"] != null && row["CreateUser"].ToString() != "")
				{
					oa_Goods_Apply.CreateUser = new Guid(row["CreateUser"].ToString());
				}
				if (row["UserName"] != null)
				{
					oa_Goods_Apply.UserName = row["UserName"].ToString();
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_Goods_Apply.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["PlanTime"] != null && row["PlanTime"].ToString() != "")
				{
					oa_Goods_Apply.PlanTime = new DateTime?(DateTime.Parse(row["PlanTime"].ToString()));
				}
				if (row["DeptID"] != null && row["DeptID"].ToString() != "")
				{
					oa_Goods_Apply.DeptID = new int?(int.Parse(row["DeptID"].ToString()));
				}
				if (row["DeptName"] != null)
				{
					oa_Goods_Apply.DeptName = row["DeptName"].ToString();
				}
				if (row["ApplyMarks"] != null)
				{
					oa_Goods_Apply.ApplyMarks = row["ApplyMarks"].ToString();
				}
				if (row["TotalCount"] != null && row["TotalCount"].ToString() != "")
				{
					oa_Goods_Apply.TotalCount = new int?(int.Parse(row["TotalCount"].ToString()));
				}
				if (row["TotalPrice"] != null && row["TotalPrice"].ToString() != "")
				{
					oa_Goods_Apply.TotalPrice = new decimal?(decimal.Parse(row["TotalPrice"].ToString()));
				}
				if (row["Status"] != null && row["Status"].ToString() != "")
				{
					oa_Goods_Apply.Status = new int?(int.Parse(row["Status"].ToString()));
				}
				if (row["IsCheck"] != null && row["IsCheck"].ToString() != "")
				{
					if (row["IsCheck"].ToString() == "1" || row["IsCheck"].ToString().ToLower() == "true")
					{
						oa_Goods_Apply.IsCheck = true;
					}
					else
					{
						oa_Goods_Apply.IsCheck = false;
					}
				}
				if (row["CheckUser"] != null && row["CheckUser"].ToString() != "")
				{
					oa_Goods_Apply.CheckUser = new Guid(row["CheckUser"].ToString());
				}
				if (row["CheckTime"] != null && row["CheckTime"].ToString() != "")
				{
					oa_Goods_Apply.CheckTime = new DateTime?(DateTime.Parse(row["CheckTime"].ToString()));
				}
				if (row["Remark"] != null)
				{
					oa_Goods_Apply.Remark = row["Remark"].ToString();
				}
				if (row["IsOver"] != null && row["IsOver"].ToString() != "")
				{
					if (row["IsOver"].ToString() == "1" || row["IsOver"].ToString().ToLower() == "true")
					{
						oa_Goods_Apply.IsOver = true;
					}
					else
					{
						oa_Goods_Apply.IsOver = false;
					}
				}
				if (row["AreaId"] != null && row["AreaId"].ToString() != "")
				{
					oa_Goods_Apply.AreaId = new int?(int.Parse(row["AreaId"].ToString()));
				}
				if (row["AreaPath"] != null)
				{
					oa_Goods_Apply.AreaPath = row["AreaPath"].ToString();
				}
			}
			return oa_Goods_Apply;
		}

		// Token: 0x060001CF RID: 463 RVA: 0x000242F4 File Offset: 0x000224F4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ApplyID,ApplyNo,ApplyName,CreateUser,UserName,CreateTime,PlanTime,DeptID,DeptName,ApplyMarks,TotalCount,TotalPrice,Status,IsCheck,CheckUser,CheckTime,Remark,IsOver,AreaId,AreaPath ");
			stringBuilder.Append(" FROM OA_Goods_Apply ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00024350 File Offset: 0x00022550
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ApplyID,ApplyNo,ApplyName,CreateUser,UserName,CreateTime,PlanTime,DeptID,DeptName,ApplyMarks,TotalCount,TotalPrice,Status,IsCheck,CheckUser,CheckTime,Remark,IsOver,AreaId,AreaPath ");
			stringBuilder.Append(" FROM OA_Goods_Apply ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x000243E8 File Offset: 0x000225E8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Goods_Apply ");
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

		// Token: 0x060001D2 RID: 466 RVA: 0x00024444 File Offset: 0x00022644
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
				stringBuilder.Append("order by T.ApplyID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_Goods_Apply T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x000244F8 File Offset: 0x000226F8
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
										result = "<font color=blue>入库中</font>";
									}
									else
									{
										result = "入库中";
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
							result = "<font color=blue>申购中</font>";
						}
						else
						{
							result = "申购中";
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

		// Token: 0x060001D4 RID: 468 RVA: 0x000245B4 File Offset: 0x000227B4
		public void DeleteApplyInfos(int applyID)
		{
			OA_Goods_Apply model = this.GetModel(applyID);
			OA_Goods_ApplyInfos oa_Goods_ApplyInfos = new OA_Goods_ApplyInfos();
			string text = "";
			foreach (object obj in oa_Goods_ApplyInfos.GetList("ApplyNo='" + model.ApplyNo + "'").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				text = text + dataRow["InfoID"].ToString() + ",";
			}
			if (text.Length > 0)
			{
				text = text.Remove(text.Length - 1);
			}
			oa_Goods_ApplyInfos.DeleteList(text);
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x00024684 File Offset: 0x00022884
		public void SetOver(int applyId)
		{
			OA_Goods_Apply model = this.GetModel(applyId);
			if (model != null)
			{
				model.Status = new int?(2);
				this.Update(model);
			}
		}
	}
}
