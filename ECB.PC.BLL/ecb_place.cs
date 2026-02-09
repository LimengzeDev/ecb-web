using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000024 RID: 36
	public class ecb_place
	{
		// Token: 0x060001D0 RID: 464 RVA: 0x0001B410 File Offset: 0x00019610
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_place");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x0001B474 File Offset: 0x00019674
		public bool Add(ecb_place model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_place(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,Code,Name,ShortName,Location,CategoryCode,MaxNum,ManageUserId,PlaceDesc,ImgUrls)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@Code,@Name,@ShortName,@Location,@CategoryCode,@MaxNum,@ManageUserId,@PlaceDesc,@ImgUrls)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 200),
				new SqlParameter("@Code", SqlDbType.NVarChar, 20),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@ShortName", SqlDbType.NVarChar, 50),
				new SqlParameter("@Location", SqlDbType.NVarChar, 50),
				new SqlParameter("@CategoryCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@MaxNum", SqlDbType.Int, 4),
				new SqlParameter("@ManageUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PlaceDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@ImgUrls", SqlDbType.NVarChar, -1)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.Code;
			array[4].Value = model.Name;
			array[5].Value = model.ShortName;
			array[6].Value = model.Location;
			array[7].Value = model.CategoryCode;
			array[8].Value = model.MaxNum;
			array[9].Value = model.ManageUserId;
			array[10].Value = model.PlaceDesc;
			array[11].Value = model.ImgUrls;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0001B688 File Offset: 0x00019888
		public bool Update(ecb_place model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_place set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("Code=@Code,");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("ShortName=@ShortName,");
			stringBuilder.Append("Location=@Location,");
			stringBuilder.Append("CategoryCode=@CategoryCode,");
			stringBuilder.Append("MaxNum=@MaxNum,");
			stringBuilder.Append("ManageUserId=@ManageUserId,");
			stringBuilder.Append("PlaceDesc=@PlaceDesc,");
			stringBuilder.Append("ImgUrls=@ImgUrls");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 200),
				new SqlParameter("@Code", SqlDbType.NVarChar, 20),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@ShortName", SqlDbType.NVarChar, 50),
				new SqlParameter("@Location", SqlDbType.NVarChar, 50),
				new SqlParameter("@CategoryCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@MaxNum", SqlDbType.Int, 4),
				new SqlParameter("@ManageUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PlaceDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@ImgUrls", SqlDbType.NVarChar, -1),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.Code;
			array[3].Value = model.Name;
			array[4].Value = model.ShortName;
			array[5].Value = model.Location;
			array[6].Value = model.CategoryCode;
			array[7].Value = model.MaxNum;
			array[8].Value = model.ManageUserId;
			array[9].Value = model.PlaceDesc;
			array[10].Value = model.ImgUrls;
			array[11].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0001B8FC File Offset: 0x00019AFC
		public bool Delete(string Code)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_place ");
			stringBuilder.Append(" where Code=@Code");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Code", SqlDbType.NVarChar, 20)
			};
			array[0].Value = Code;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0001B970 File Offset: 0x00019B70
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_place ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0001B9E8 File Offset: 0x00019BE8
		public bool DeleteList(string SortIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_place ");
			stringBuilder.Append(" where SortID in (" + SortIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0001BA40 File Offset: 0x00019C40
		public ecb_place GetModel(string Code)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,Code,Name,ShortName,Location,CategoryCode,MaxNum,SortID,ManageUserId,PlaceDesc,ImgUrls from ecb_place ");
			stringBuilder.Append(" where Code=@Code");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Code", SqlDbType.NVarChar, 20)
			};
			array[0].Value = Code;
			ecb_place ecb_place = new ecb_place();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_place result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0001BAEC File Offset: 0x00019CEC
		public ecb_place GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,Code,Name,ShortName,Location,CategoryCode,MaxNum,SortID,ManageUserId,PlaceDesc,ImgUrls from ecb_place ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_place ecb_place = new ecb_place();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_place result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0001BB9C File Offset: 0x00019D9C
		public ecb_place DataRowToModel(DataRow row)
		{
			ecb_place ecb_place = new ecb_place();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["Id"] != null && row["Id"].ToString() != "";
				if (flag2)
				{
					ecb_place.Id = new Guid(row["Id"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_place.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_place.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["Code"] != null;
				if (flag5)
				{
					ecb_place.Code = row["Code"].ToString();
				}
				bool flag6 = row["Name"] != null;
				if (flag6)
				{
					ecb_place.Name = row["Name"].ToString();
				}
				bool flag7 = row["ShortName"] != null;
				if (flag7)
				{
					ecb_place.ShortName = row["ShortName"].ToString();
				}
				bool flag8 = row["Location"] != null;
				if (flag8)
				{
					ecb_place.Location = row["Location"].ToString();
				}
				bool flag9 = row["CategoryCode"] != null;
				if (flag9)
				{
					ecb_place.CategoryCode = row["CategoryCode"].ToString();
				}
				bool flag10 = row["MaxNum"] != null && row["MaxNum"].ToString() != "";
				if (flag10)
				{
					ecb_place.MaxNum = new int?(int.Parse(row["MaxNum"].ToString()));
				}
				bool flag11 = row["SortID"] != null && row["SortID"].ToString() != "";
				if (flag11)
				{
					ecb_place.SortID = int.Parse(row["SortID"].ToString());
				}
				bool flag12 = row["ManageUserId"] != null && row["ManageUserId"].ToString() != "";
				if (flag12)
				{
					ecb_place.ManageUserId = new Guid(row["ManageUserId"].ToString());
				}
				bool flag13 = row["PlaceDesc"] != null;
				if (flag13)
				{
					ecb_place.PlaceDesc = row["PlaceDesc"].ToString();
				}
				bool flag14 = row["ImgUrls"] != null;
				if (flag14)
				{
					ecb_place.ImgUrls = row["ImgUrls"].ToString();
				}
			}
			return ecb_place;
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x0001BEB8 File Offset: 0x0001A0B8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,Code,Name,ShortName,Location,CategoryCode,MaxNum,SortID,ManageUserId,PlaceDesc,ImgUrls ");
			stringBuilder.Append(" FROM ecb_place ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0001BF1C File Offset: 0x0001A11C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,Code,Name,ShortName,Location,CategoryCode,MaxNum,SortID,ManageUserId,PlaceDesc,ImgUrls ");
			stringBuilder.Append(" FROM ecb_place ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0001BFC0 File Offset: 0x0001A1C0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_place ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			bool flag2 = single == null;
			int result;
			if (flag2)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0001C030 File Offset: 0x0001A230
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			bool flag = !string.IsNullOrEmpty(orderby.Trim());
			if (flag)
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.SortID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_place T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0001C0FC File Offset: 0x0001A2FC
		public DataSet GetAllList()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,Code,Name,ShortName,Location,CategoryCode,MaxNum,SortID,ManageUserId,PlaceDesc,ImgUrls ");
			stringBuilder.Append(" FROM ecb_place ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0001C138 File Offset: 0x0001A338
		public DataSet GetClassPlaceList(int columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,Code,Name,ShortName,Location,CategoryCode,MaxNum,SortID,ManageUserId,PlaceDesc,ImgUrls ");
			stringBuilder.Append(" FROM ecb_place a where a.ColumnId=@ColumnId and a.CategoryCode='01' order by a.SortID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int)
			};
			array[0].Value = columnId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}
	}
}
