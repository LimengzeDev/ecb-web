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
	// Token: 0x02000022 RID: 34
	public class OA_GongWen_Outer_View
	{
		// Token: 0x060001A1 RID: 417 RVA: 0x00020BD4 File Offset: 0x0001EDD4
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_GongWen_Outer_View");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00020C34 File Offset: 0x0001EE34
		public bool Add(OA_GongWen_Outer_View model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_GongWen_Outer_View(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,GongWenId,Viewer,ViewerType,Mark,JZMark,FJZMark,UpdateTime,CreatTime,Creator,IsRead,ReadTime,Node)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GongWenId,@Viewer,@ViewerType,@Mark,@JZMark,@FJZMark,@UpdateTime,@CreatTime,@Creator,@IsRead,@ReadTime,@Node)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Viewer", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ViewerType", SqlDbType.NVarChar, 1),
				new SqlParameter("@Mark", SqlDbType.NVarChar, 2000),
				new SqlParameter("@JZMark", SqlDbType.NVarChar, 2000),
				new SqlParameter("@FJZMark", SqlDbType.NVarChar, 2000),
				new SqlParameter("@UpdateTime", SqlDbType.DateTime),
				new SqlParameter("@CreatTime", SqlDbType.DateTime),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsRead", SqlDbType.Int, 4),
				new SqlParameter("@ReadTime", SqlDbType.DateTime),
				new SqlParameter("@Node", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = Guid.NewGuid();
			array[4].Value = Guid.NewGuid();
			array[5].Value = model.ViewerType;
			array[6].Value = model.Mark;
			array[7].Value = model.JZMark;
			array[8].Value = model.FJZMark;
			array[9].Value = model.UpdateTime;
			array[10].Value = model.CreatTime;
			array[11].Value = Guid.NewGuid();
			array[12].Value = model.IsRead;
			array[13].Value = model.ReadTime;
			array[14].Value = model.Node;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00020EA0 File Offset: 0x0001F0A0
		public bool Update(OA_GongWen_Outer_View model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_GongWen_Outer_View set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("GongWenId=@GongWenId,");
			stringBuilder.Append("Viewer=@Viewer,");
			stringBuilder.Append("ViewerType=@ViewerType,");
			stringBuilder.Append("Mark=@Mark,");
			stringBuilder.Append("JZMark=@JZMark,");
			stringBuilder.Append("FJZMark=@FJZMark,");
			stringBuilder.Append("UpdateTime=@UpdateTime,");
			stringBuilder.Append("CreatTime=@CreatTime,");
			stringBuilder.Append("Creator=@Creator,");
			stringBuilder.Append("IsRead=@IsRead,");
			stringBuilder.Append("ReadTime=@ReadTime,");
			stringBuilder.Append("Node=@Node");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Viewer", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ViewerType", SqlDbType.NVarChar, 1),
				new SqlParameter("@Mark", SqlDbType.NVarChar, 2000),
				new SqlParameter("@JZMark", SqlDbType.NVarChar, 2000),
				new SqlParameter("@FJZMark", SqlDbType.NVarChar, 2000),
				new SqlParameter("@UpdateTime", SqlDbType.DateTime),
				new SqlParameter("@CreatTime", SqlDbType.DateTime),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsRead", SqlDbType.Int, 4),
				new SqlParameter("@ReadTime", SqlDbType.DateTime),
				new SqlParameter("@Node", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.GongWenId;
			array[3].Value = model.Viewer;
			array[4].Value = model.ViewerType;
			array[5].Value = model.Mark;
			array[6].Value = model.JZMark;
			array[7].Value = model.FJZMark;
			array[8].Value = model.UpdateTime;
			array[9].Value = model.CreatTime;
			array[10].Value = model.Creator;
			array[11].Value = model.IsRead;
			array[12].Value = model.ReadTime;
			array[13].Value = model.Node;
			array[14].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x000211A0 File Offset: 0x0001F3A0
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_GongWen_Outer_View ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00021208 File Offset: 0x0001F408
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_GongWen_Outer_View ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00021254 File Offset: 0x0001F454
		public OA_GongWen_Outer_View GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,GongWenId,Viewer,ViewerType,Mark,JZMark,FJZMark,UpdateTime,CreatTime,Creator,IsRead,ReadTime,Node from OA_GongWen_Outer_View ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			new OA_GongWen_Outer_View();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x000212F4 File Offset: 0x0001F4F4
		public OA_GongWen_Outer_View DataRowToModel(DataRow row)
		{
			OA_GongWen_Outer_View oa_GongWen_Outer_View = new OA_GongWen_Outer_View();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					oa_GongWen_Outer_View.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					oa_GongWen_Outer_View.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					oa_GongWen_Outer_View.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["GongWenId"] != null && row["GongWenId"].ToString() != "")
				{
					oa_GongWen_Outer_View.GongWenId = new Guid(row["GongWenId"].ToString());
				}
				if (row["Viewer"] != null && row["Viewer"].ToString() != "")
				{
					oa_GongWen_Outer_View.Viewer = new Guid(row["Viewer"].ToString());
				}
				if (row["ViewerType"] != null)
				{
					oa_GongWen_Outer_View.ViewerType = row["ViewerType"].ToString();
				}
				if (row["Mark"] != null)
				{
					oa_GongWen_Outer_View.Mark = row["Mark"].ToString();
				}
				if (row["JZMark"] != null)
				{
					oa_GongWen_Outer_View.JZMark = row["JZMark"].ToString();
				}
				if (row["FJZMark"] != null)
				{
					oa_GongWen_Outer_View.FJZMark = row["FJZMark"].ToString();
				}
				if (row["UpdateTime"] != null && row["UpdateTime"].ToString() != "")
				{
					oa_GongWen_Outer_View.UpdateTime = new DateTime?(DateTime.Parse(row["UpdateTime"].ToString()));
				}
				if (row["CreatTime"] != null && row["CreatTime"].ToString() != "")
				{
					oa_GongWen_Outer_View.CreatTime = DateTime.Parse(row["CreatTime"].ToString());
				}
				if (row["Creator"] != null && row["Creator"].ToString() != "")
				{
					oa_GongWen_Outer_View.Creator = new Guid(row["Creator"].ToString());
				}
				if (row["IsRead"] != null && row["IsRead"].ToString() != "")
				{
					oa_GongWen_Outer_View.IsRead = int.Parse(row["IsRead"].ToString());
				}
				if (row["ReadTime"] != null && row["ReadTime"].ToString() != "")
				{
					oa_GongWen_Outer_View.ReadTime = new DateTime?(DateTime.Parse(row["ReadTime"].ToString()));
				}
				if (row["Node"] != null && row["Node"].ToString() != "")
				{
					oa_GongWen_Outer_View.Node = int.Parse(row["Node"].ToString());
				}
			}
			return oa_GongWen_Outer_View;
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00021670 File Offset: 0x0001F870
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,GongWenId,Viewer,ViewerType,Mark,JZMark,FJZMark,UpdateTime,CreatTime,Creator,IsRead,ReadTime,Node ");
			stringBuilder.Append(" FROM OA_GongWen_Outer_View ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x000216CC File Offset: 0x0001F8CC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,GongWenId,Viewer,ViewerType,Mark,JZMark,FJZMark,UpdateTime,CreatTime,Creator,IsRead,ReadTime,Node ");
			stringBuilder.Append(" FROM OA_GongWen_Outer_View ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00021764 File Offset: 0x0001F964
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_GongWen_Outer_View ");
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

		// Token: 0x060001AB RID: 427 RVA: 0x000217C0 File Offset: 0x0001F9C0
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
			stringBuilder.Append(")AS Row, T.*  from OA_GongWen_Outer_View T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00021874 File Offset: 0x0001FA74
		public string[] GetViewersString(Guid gongwenId, CommonEnum.OuterNode node)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select b.CName,b.UserId,c.UserName from OA_GongWen_Outer_View a left join aspnet_Membership b on a.Viewer=b.UserId left join aspnet_Users c on b.UserId=c.UserId ");
			stringBuilder.Append(" where GongWenId=@GongWenId and Node=@Node");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Node", SqlDbType.Int, 4)
			};
			array[0].Value = gongwenId;
			array[1].Value = (int)node;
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

		// Token: 0x060001AD RID: 429 RVA: 0x00021A94 File Offset: 0x0001FC94
		public OA_GongWen_Outer_View GetViewers(Guid gongwenId, CommonEnum.OuterNode node, Guid userId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select * from OA_GongWen_Outer_View where GongWenId=@GongWenId and Node=@Node and Viewer=@Viewer");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Node", SqlDbType.Int, 4),
				new SqlParameter("@Viewer", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = gongwenId;
			array[1].Value = (int)node;
			array[2].Value = userId;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00021B60 File Offset: 0x0001FD60
		public List<OA_GongWen_Outer_View> GetViewers(Guid gongwenId, CommonEnum.OuterNode node)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select * from OA_GongWen_Outer_View where GongWenId=@GongWenId and Node=@Node");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Node", SqlDbType.Int, 4)
			};
			array[0].Value = gongwenId;
			array[1].Value = (int)node;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			List<OA_GongWen_Outer_View> list = new List<OA_GongWen_Outer_View>();
			if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in dataSet.Tables[0].Rows)
				{
					DataRow row = (DataRow)obj;
					list.Add(this.DataRowToModel(row));
				}
			}
			return list;
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00021C60 File Offset: 0x0001FE60
		public int GetChengBanNotWriteCount(Guid gongwenId, Guid userId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select count(1) from OA_GongWen_Outer_View where GongWenId=@GongWenId and Node=@Node and Viewer<>@Viewer and isnull(Mark,'')=''");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Node", SqlDbType.Int, 4),
				new SqlParameter("@Viewer", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = gongwenId;
			array[1].Value = 4;
			array[2].Value = userId;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00021CFC File Offset: 0x0001FEFC
		public int GetPiBanNotWriteCount(Guid gongwenId, Guid userId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select count(1) from OA_GongWen_Outer_View where GongWenId=@GongWenId and Node=@Node and Viewer<>@Viewer and isnull(FJZMark,'')=''");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Node", SqlDbType.Int, 4),
				new SqlParameter("@Viewer", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = gongwenId;
			array[1].Value = 3;
			array[2].Value = userId;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00021D98 File Offset: 0x0001FF98
		public DataSet GetAreaList(Guid gongwenId, CommonEnum.OuterNode node)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select distinct a.ColumnId,b.AreaName from OA_GongWen_Outer_View a left join BM_Areas b on a.ColumnId=b.ColumnId where GongWenId=@GongWenId and Node=@Node");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Node", SqlDbType.Int, 4)
			};
			array[0].Value = gongwenId;
			array[1].Value = (int)node;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}
	}
}
