using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using Newtonsoft.Json;
using OA.Common;
using OA.Model;
using YunEdu.Authority;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000023 RID: 35
	public class OA_GongWen_View_Record
	{
		// Token: 0x060001B3 RID: 435 RVA: 0x00021E14 File Offset: 0x00020014
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_GongWen_View_Record");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00021E74 File Offset: 0x00020074
		public bool Add(OA_GongWen_View_Record model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_GongWen_View_Record(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,GongWenId,Viewer,ViewerType,Mark,CheckResult,UpdateTime,CreatTime,Creator,IsOver,IsRead,LevelIssued,LevelInside)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GongWenId,@Viewer,@ViewerType,@Mark,@CheckResult,@UpdateTime,@CreatTime,@Creator,@IsOver,@IsRead,@LevelIssued,@LevelInside)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Viewer", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ViewerType", SqlDbType.NVarChar, 1),
				new SqlParameter("@Mark", SqlDbType.NVarChar, 2000),
				new SqlParameter("@CheckResult", SqlDbType.Int, 4),
				new SqlParameter("@UpdateTime", SqlDbType.DateTime),
				new SqlParameter("@CreatTime", SqlDbType.DateTime),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsOver", SqlDbType.Int, 4),
				new SqlParameter("@IsRead", SqlDbType.Int, 4),
				new SqlParameter("LevelIssued", SqlDbType.Int, 4),
				new SqlParameter("LevelInside", SqlDbType.Int, 4)
			};
			array[0].Value = (model.Id = Guid.NewGuid());
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.GongWenId;
			array[4].Value = model.Viewer;
			array[5].Value = model.ViewerType;
			array[6].Value = model.Mark;
			array[7].Value = model.CheckResult;
			array[8].Value = model.UpdateTime;
			array[9].Value = model.CreatTime;
			array[10].Value = model.Creator;
			array[11].Value = model.IsOver;
			array[12].Value = model.IsRead;
			array[13].Value = model.LevelIssued;
			array[14].Value = model.LevelInside;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x000220EC File Offset: 0x000202EC
		public bool Update(OA_GongWen_View_Record model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_GongWen_View_Record set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("GongWenId=@GongWenId,");
			stringBuilder.Append("Viewer=@Viewer,");
			stringBuilder.Append("ViewerType=@ViewerType,");
			stringBuilder.Append("Mark=@Mark,");
			stringBuilder.Append("CheckResult=@CheckResult,");
			stringBuilder.Append("UpdateTime=@UpdateTime,");
			stringBuilder.Append("CreatTime=@CreatTime,");
			stringBuilder.Append("Creator=@Creator,");
			stringBuilder.Append("IsOver=@IsOver,");
			stringBuilder.Append("IsRead=@IsRead,");
			stringBuilder.Append("LevelIssued=@LevelIssued,");
			stringBuilder.Append("LevelInside=@LevelInside");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Viewer", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ViewerType", SqlDbType.NVarChar, 1),
				new SqlParameter("@Mark", SqlDbType.NVarChar, 2000),
				new SqlParameter("@CheckResult", SqlDbType.Int, 4),
				new SqlParameter("@UpdateTime", SqlDbType.DateTime),
				new SqlParameter("@CreatTime", SqlDbType.DateTime),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsOver", SqlDbType.Int, 4),
				new SqlParameter("@IsRead", SqlDbType.Int, 4),
				new SqlParameter("LevelIssued", SqlDbType.Int, 4),
				new SqlParameter("LevelInside", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.GongWenId;
			array[3].Value = model.Viewer;
			array[4].Value = model.ViewerType;
			array[5].Value = model.Mark;
			array[6].Value = model.CheckResult;
			array[7].Value = model.UpdateTime;
			array[8].Value = model.CreatTime;
			array[9].Value = model.Creator;
			array[10].Value = model.IsOver;
			array[11].Value = model.IsRead;
			array[12].Value = model.LevelIssued;
			array[13].Value = model.LevelInside;
			array[14].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x000223EC File Offset: 0x000205EC
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_GongWen_View_Record ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00022454 File Offset: 0x00020654
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_GongWen_View_Record ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x000224A0 File Offset: 0x000206A0
		public OA_GongWen_View_Record GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,GongWenId,Viewer,ViewerType,Mark,CheckResult,UpdateTime,CreatTime,Creator,IsOver,IsRead,LevelIssued,LevelInside from OA_GongWen_View_Record ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			new OA_GongWen_View_Record();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00022540 File Offset: 0x00020740
		public OA_GongWen_View_Record DataRowToModel(DataRow row)
		{
			OA_GongWen_View_Record oa_GongWen_View_Record = new OA_GongWen_View_Record();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					oa_GongWen_View_Record.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					oa_GongWen_View_Record.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					oa_GongWen_View_Record.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["GongWenId"] != null && row["GongWenId"].ToString() != "")
				{
					oa_GongWen_View_Record.GongWenId = new Guid(row["GongWenId"].ToString());
				}
				if (row["Viewer"] != null && row["Viewer"].ToString() != "")
				{
					oa_GongWen_View_Record.Viewer = new Guid(row["Viewer"].ToString());
				}
				if (row["ViewerType"] != null)
				{
					oa_GongWen_View_Record.ViewerType = row["ViewerType"].ToString();
				}
				if (row["Mark"] != null)
				{
					oa_GongWen_View_Record.Mark = row["Mark"].ToString();
				}
				if (row["CheckResult"] != null && row["CheckResult"].ToString() != "")
				{
					oa_GongWen_View_Record.CheckResult = new int?(int.Parse(row["CheckResult"].ToString()));
				}
				if (row["UpdateTime"] != null && row["UpdateTime"].ToString() != "")
				{
					oa_GongWen_View_Record.UpdateTime = new DateTime?(DateTime.Parse(row["UpdateTime"].ToString()));
				}
				if (row["CreatTime"] != null && row["CreatTime"].ToString() != "")
				{
					oa_GongWen_View_Record.CreatTime = DateTime.Parse(row["CreatTime"].ToString());
				}
				if (row["Creator"] != null && row["Creator"].ToString() != "")
				{
					oa_GongWen_View_Record.Creator = new Guid(row["Creator"].ToString());
				}
				if (row["IsOver"] != null && row["IsOver"].ToString() != "")
				{
					oa_GongWen_View_Record.IsOver = new int?(int.Parse(row["IsOver"].ToString()));
				}
				if (row["IsRead"] != null && row["IsRead"].ToString() != "")
				{
					oa_GongWen_View_Record.IsRead = int.Parse(row["IsRead"].ToString());
				}
				if (row["LevelIssued"] != null && row["LevelIssued"].ToString() != "")
				{
					oa_GongWen_View_Record.LevelIssued = Convert.ToInt32(row["LevelIssued"].ToString());
				}
				if (row["LevelInside"] != null && row["LevelInside"].ToString() != "")
				{
					oa_GongWen_View_Record.LevelInside = Convert.ToInt32(row["LevelInside"].ToString());
				}
			}
			return oa_GongWen_View_Record;
		}

		// Token: 0x060001BA RID: 442 RVA: 0x00022904 File Offset: 0x00020B04
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,GongWenId,Viewer,ViewerType,Mark,CheckResult,UpdateTime,CreatTime,Creator,IsOver,IsRead,LevelIssued,LevelInside ");
			stringBuilder.Append(" FROM OA_GongWen_View_Record ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00022960 File Offset: 0x00020B60
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,GongWenId,Viewer,ViewerType,Mark,CheckResult,UpdateTime,CreatTime,Creator,IsOver,IsRead,LevelIssued,LevelInside ");
			stringBuilder.Append(" FROM OA_GongWen_View_Record ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001BC RID: 444 RVA: 0x000229F8 File Offset: 0x00020BF8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_GongWen_View_Record ");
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

		// Token: 0x060001BD RID: 445 RVA: 0x00022A54 File Offset: 0x00020C54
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
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_GongWen_View_Record T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00022B08 File Offset: 0x00020D08
		public string GetNameString(Guid gongwenId, CommonEnum.ViewerType viewType)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select b.CName from OA_GongWen_View_Record a left join aspnet_Membership b on a.Viewer=b.UserId");
			stringBuilder.Append(" where GongWenId=@GongWenId and ViewerType=@ViewerType");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ViewerType", SqlDbType.NVarChar, 1)
			};
			array[0].Value = gongwenId;
			array[1].Value = (int)viewType;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			List<string> list = new List<string>();
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in dataSet.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["CName"] != null && !string.IsNullOrEmpty(dataRow["CName"].ToString()))
					{
						list.Add(dataRow["CName"].ToString());
					}
				}
				return string.Join(",", list);
			}
			return "";
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00022C54 File Offset: 0x00020E54
		public string GetNameStringIssued(Guid gongwenId, CommonEnum.ViewerType viewType, int levelIssued)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select b.CName from OA_GongWen_View_Record a left join aspnet_Membership b on a.Viewer=b.UserId");
			stringBuilder.Append(" where GongWenId=@GongWenId and ViewerType=@ViewerType and LevelIssued=@LevelIssued");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ViewerType", SqlDbType.NVarChar, 1),
				new SqlParameter("@LevelIssued", SqlDbType.Int)
			};
			array[0].Value = gongwenId;
			array[1].Value = (int)viewType;
			array[2].Value = levelIssued;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			List<string> list = new List<string>();
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in dataSet.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["CName"] != null && !string.IsNullOrEmpty(dataRow["CName"].ToString()))
					{
						list.Add(dataRow["CName"].ToString());
					}
				}
				return string.Join(",", list);
			}
			return "";
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00022DBC File Offset: 0x00020FBC
		public OA_GongWen_View_Record GetModel(Guid GongWenId, CommonEnum.ViewerType viewType, int Level, Guid Viewer, string LevelNaem)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,GongWenId,Viewer,ViewerType,Mark,CheckResult,UpdateTime,CreatTime,Creator,IsOver,IsRead,LevelIssued,LevelInside from OA_GongWen_View_Record ");
			stringBuilder.Append(" where GongWenId=@GongWenId and Viewer=@Viewer and  ViewerType=@ViewerType and  " + LevelNaem + "=@Level");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Viewer", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ViewerType", SqlDbType.NVarChar, 1),
				new SqlParameter("@Level", SqlDbType.Int)
			};
			array[0].Value = GongWenId;
			array[1].Value = Viewer;
			array[2].Value = (int)viewType;
			array[3].Value = Level;
			new OA_GongWen_View_Record();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00022EC4 File Offset: 0x000210C4
		public string GetNameStringLast(Guid gongwenId, CommonEnum.ViewerType viewType, string code)
		{
			string text = "";
			if (viewType == CommonEnum.ViewerType.pibanren)
			{
				text = " and Creator='" + new AdminCommonJC().UserId + "'";
			}
			if (viewType == CommonEnum.ViewerType.lingdao)
			{
				text = string.Concat(new object[]
				{
					" and a.Viewer in (SELECT Creator FROM dbo.OA_GongWen_View_Record WHERE GongWenId=@GongWenId and ViewerType='",
					8,
					"' AND Viewer='",
					new AdminCommonJC().UserId,
					"')"
				});
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select b.CName from OA_GongWen_View_Record a left join aspnet_Membership b on a.Viewer=b.UserId");
			stringBuilder.Append(string.Concat(new string[]
			{
				" where GongWenId=@GongWenId and ViewerType=@ViewerType AND ",
				code,
				" = (SELECT ISNULL(max(",
				code,
				"),0) FROM OA_GongWen_View_Record where GongWenId=@GongWenId and ViewerType=@ViewerType )",
				text
			}));
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ViewerType", SqlDbType.NVarChar, 1)
			};
			array[0].Value = gongwenId;
			array[1].Value = (int)viewType;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			List<string> list = new List<string>();
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in dataSet.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["CName"] != null && !string.IsNullOrEmpty(dataRow["CName"].ToString()))
					{
						list.Add(dataRow["CName"].ToString());
					}
				}
				return string.Join(",", list);
			}
			return "";
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x000230B4 File Offset: 0x000212B4
		public string[] GetViewerInfoStrLast(Guid gongwenId, CommonEnum.ViewerType viewType, bool Inside)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string str = string.Empty;
			if (Inside)
			{
				str = "LevelInside";
			}
			else
			{
				str = "LevelIssued";
			}
			stringBuilder.Append(" DECLARE @MaxLevel INT");
			stringBuilder.Append(" SELECT @MaxLevel=ISNULL(MAX(a." + str + "),0) FROM dbo.OA_GongWen_View_Record a WHERE a.GongWenId=@GongWenId AND a.ViewerType=@ViewerType");
			stringBuilder.Append(" select b.CName,b.UserId,c.UserName from OA_GongWen_View_Record a left join aspnet_Membership b on a.Viewer=b.UserId left join aspnet_Users c on b.UserId=c.UserId ");
			stringBuilder.Append(" where GongWenId=@GongWenId and ViewerType=@ViewerType and " + str + "=@MaxLevel");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ViewerType", SqlDbType.NVarChar, 1)
			};
			array[0].Value = gongwenId;
			array[1].Value = (int)viewType;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			string[] array2 = new string[]
			{
				"",
				""
			};
			List<Reciver> list = new List<Reciver>();
			List<string> list2 = new List<string>();
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in dataSet.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["CName"] != null && !string.IsNullOrEmpty(dataRow["CName"].ToString()))
					{
						list2.Add(dataRow["CName"].ToString());
						list.Add(new Reciver
						{
							Name = dataRow["CName"].ToString(),
							UserName = dataRow["UserName"].ToString(),
							UserId = dataRow["UserId"].ToString()
						});
					}
				}
				array2[0] = string.Join(",", list2);
				array2[1] = JsonConvert.SerializeObject(list, new JsonSerializerSettings
				{
					NullValueHandling = NullValueHandling.Ignore
				}).TrimStart(new char[]
				{
					'['
				}).TrimEnd(new char[]
				{
					']'
				}) + ",";
			}
			return array2;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00023320 File Offset: 0x00021520
		public OA_GongWen_View_Record GetViewer(Guid gongwenId, CommonEnum.ViewerType viewType, bool Inside)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string str = string.Empty;
			if (Inside)
			{
				str = "LevelInside";
			}
			else
			{
				str = "LevelIssued";
			}
			stringBuilder.Append(" DECLARE @MaxLevel INT");
			stringBuilder.Append(" SELECT @MaxLevel=ISNULL(MAX(a." + str + "),0) FROM dbo.OA_GongWen_View_Record a WHERE a.GongWenId=@GongWenId AND a.ViewerType=@ViewerType");
			stringBuilder.Append(" select top 1 a.* from OA_GongWen_View_Record a left join aspnet_Membership b on a.Viewer=b.UserId");
			stringBuilder.Append(" where GongWenId=@GongWenId and ViewerType=@ViewerType and " + str + "=@MaxLevel");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ViewerType", SqlDbType.NVarChar, 1)
			};
			array[0].Value = gongwenId;
			array[1].Value = (int)viewType;
			new OA_GongWen_View_Record();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00023428 File Offset: 0x00021628
		public DataSet GetList(string tabName, string fileName, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select " + fileName);
			stringBuilder.Append(" FROM  " + tabName);
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00023490 File Offset: 0x00021690
		public bool Exists(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_GongWen_View_Record");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Exists(stringBuilder.ToString(), null);
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x000234E0 File Offset: 0x000216E0
		public DataSet GetAreaList(Guid id, CommonEnum.ViewerType viewType)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			stringBuilder.Append(" distinct a.ColumnId,b.AreaName ");
			stringBuilder.Append(" FROM OA_GongWen_View_Record a left join BM_Areas b on a.ColumnId=b.ColumnId ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" where GongWenId='",
				id,
				"' AND ViewerType = ",
				(int)viewType
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
