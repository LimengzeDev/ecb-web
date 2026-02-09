using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using Newtonsoft.Json;
using OA.Common;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000021 RID: 33
	public class OA_GongWen_Outer_NoAudit_View
	{
		// Token: 0x06000193 RID: 403 RVA: 0x0001FE7C File Offset: 0x0001E07C
		public bool Add(OA_GongWen_Outer_NoAudit_View model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_GongWen_Outer_NoAudit_View(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,GongWenId,Viewer,Mark,UpdateTime,CreatTime,Creator,IsRead,ReadTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GongWenId,@Viewer,@Mark,@UpdateTime,@CreatTime,@Creator,@IsRead,@ReadTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Viewer", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Mark", SqlDbType.NVarChar, 2000),
				new SqlParameter("@UpdateTime", SqlDbType.DateTime),
				new SqlParameter("@CreatTime", SqlDbType.DateTime),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsRead", SqlDbType.Int, 4),
				new SqlParameter("@ReadTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.GongWenId;
			array[4].Value = model.Viewer;
			array[5].Value = model.Mark;
			array[6].Value = model.UpdateTime;
			array[7].Value = model.CreatTime;
			array[8].Value = model.Creator;
			array[9].Value = model.IsRead;
			array[10].Value = model.ReadTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0002005C File Offset: 0x0001E25C
		public bool Update(OA_GongWen_Outer_NoAudit_View model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_GongWen_Outer_NoAudit_View set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("GongWenId=@GongWenId,");
			stringBuilder.Append("Viewer=@Viewer,");
			stringBuilder.Append("Mark=@Mark,");
			stringBuilder.Append("UpdateTime=@UpdateTime,");
			stringBuilder.Append("CreatTime=@CreatTime,");
			stringBuilder.Append("Creator=@Creator,");
			stringBuilder.Append("IsRead=@IsRead,");
			stringBuilder.Append("ReadTime=@ReadTime");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Viewer", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Mark", SqlDbType.NVarChar, 2000),
				new SqlParameter("@UpdateTime", SqlDbType.DateTime),
				new SqlParameter("@CreatTime", SqlDbType.DateTime),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsRead", SqlDbType.Int, 4),
				new SqlParameter("@ReadTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.GongWenId;
			array[3].Value = model.Viewer;
			array[4].Value = model.Mark;
			array[5].Value = model.UpdateTime;
			array[6].Value = model.CreatTime;
			array[7].Value = model.Creator;
			array[8].Value = model.IsRead;
			array[9].Value = model.ReadTime;
			array[10].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000195 RID: 405 RVA: 0x000202A0 File Offset: 0x0001E4A0
		public bool Delete()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_GongWen_Outer_NoAudit_View ");
			stringBuilder.Append(" where ");
			SqlParameter[] cmdParms = new SqlParameter[0];
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), cmdParms, null);
			return num > 0;
		}

		// Token: 0x06000196 RID: 406 RVA: 0x000202E8 File Offset: 0x0001E4E8
		public OA_GongWen_Outer_NoAudit_View GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,GongWenId,Viewer,Mark,UpdateTime,CreatTime,Creator,IsRead,ReadTime from OA_GongWen_Outer_NoAudit_View ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			new OA_GongWen_Outer_NoAudit_View();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00020388 File Offset: 0x0001E588
		public OA_GongWen_Outer_NoAudit_View DataRowToModel(DataRow row)
		{
			OA_GongWen_Outer_NoAudit_View oa_GongWen_Outer_NoAudit_View = new OA_GongWen_Outer_NoAudit_View();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					oa_GongWen_Outer_NoAudit_View.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					oa_GongWen_Outer_NoAudit_View.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					oa_GongWen_Outer_NoAudit_View.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["GongWenId"] != null && row["GongWenId"].ToString() != "")
				{
					oa_GongWen_Outer_NoAudit_View.GongWenId = new Guid(row["GongWenId"].ToString());
				}
				if (row["Viewer"] != null && row["Viewer"].ToString() != "")
				{
					oa_GongWen_Outer_NoAudit_View.Viewer = new Guid(row["Viewer"].ToString());
				}
				if (row["Mark"] != null)
				{
					oa_GongWen_Outer_NoAudit_View.Mark = row["Mark"].ToString();
				}
				if (row["UpdateTime"] != null && row["UpdateTime"].ToString() != "")
				{
					oa_GongWen_Outer_NoAudit_View.UpdateTime = new DateTime?(DateTime.Parse(row["UpdateTime"].ToString()));
				}
				if (row["CreatTime"] != null && row["CreatTime"].ToString() != "")
				{
					oa_GongWen_Outer_NoAudit_View.CreatTime = DateTime.Parse(row["CreatTime"].ToString());
				}
				if (row["Creator"] != null && row["Creator"].ToString() != "")
				{
					oa_GongWen_Outer_NoAudit_View.Creator = new Guid(row["Creator"].ToString());
				}
				if (row["IsRead"] != null && row["IsRead"].ToString() != "")
				{
					oa_GongWen_Outer_NoAudit_View.IsRead = int.Parse(row["IsRead"].ToString());
				}
				if (row["ReadTime"] != null && row["ReadTime"].ToString() != "")
				{
					oa_GongWen_Outer_NoAudit_View.ReadTime = new DateTime?(DateTime.Parse(row["ReadTime"].ToString()));
				}
			}
			return oa_GongWen_Outer_NoAudit_View;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00020658 File Offset: 0x0001E858
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,GongWenId,Viewer,Mark,UpdateTime,CreatTime,Creator,IsRead,ReadTime ");
			stringBuilder.Append(" FROM OA_GongWen_Outer_NoAudit_View ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000199 RID: 409 RVA: 0x000206B4 File Offset: 0x0001E8B4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,GongWenId,Viewer,Mark,UpdateTime,CreatTime,Creator,IsRead,ReadTime ");
			stringBuilder.Append(" FROM OA_GongWen_Outer_NoAudit_View ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600019A RID: 410 RVA: 0x0002074C File Offset: 0x0001E94C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_GongWen_Outer_NoAudit_View ");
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

		// Token: 0x0600019B RID: 411 RVA: 0x000207A8 File Offset: 0x0001E9A8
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
			stringBuilder.Append(")AS Row, T.*  from OA_GongWen_Outer_NoAudit_View T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0002085C File Offset: 0x0001EA5C
		public string[] GetViewerInfoStr(Guid gongwenId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select b.CName,b.UserId,c.UserName from OA_GongWen_Outer_NoAudit_View a left join aspnet_Membership b on a.Viewer=b.UserId left join aspnet_Users c on b.UserId=c.UserId ");
			stringBuilder.Append(" where GongWenId=@GongWenId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = gongwenId;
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

		// Token: 0x0600019D RID: 413 RVA: 0x00020A60 File Offset: 0x0001EC60
		public OA_GongWen_Outer_NoAudit_View GetViewers(Guid gongwenId, Guid userId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select * from OA_GongWen_Outer_NoAudit_View where GongWenId=@GongWenId and Viewer=@Viewer");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Viewer", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = gongwenId;
			array[1].Value = userId;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00020B10 File Offset: 0x0001ED10
		public DataSet GetReceiptState(Guid gongwenId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select COUNT(1) total,COUNT(case when IsRead=1 then 1 end) readed from OA_GongWen_Outer_NoAudit_View  ");
			stringBuilder.Append(" where GongWenId=@GongWenId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = gongwenId;
			new OA_GongWen_Outer_NoAudit_View();
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00020B78 File Offset: 0x0001ED78
		public DataSet GetAreaList(Guid gongwenId, CommonEnum.OuterNode node)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select distinct a.ColumnId,b.AreaName from OA_GongWen_Outer_NoAudit_View a left join BM_Areas b on a.ColumnId=b.ColumnId where GongWenId=@GongWenId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = gongwenId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}
	}
}
