using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using Matrox.MatroxImagingLibrary;
using S7.Net;

namespace SiLite
{
	[Serializable]
	public class DataExport
	{
		public enum ShiftCoordinate
		{
			absolute,
			relative
		}

		public class PipeConnection
		{
			public int From { get; set; }

			public int To { get; set; }
		}

		public class RobotInfo
		{
			public float tX;

			public float tY;

			public float tZ;

			public float rZ;

			public float dia;
		}

		public List<PatternMatcher> patterns;

		public ModelFinder model;

		public string name;

		public MPoint[] mPoints;

		public bool xReversed;

		public bool yReversed;

		public bool angleReversed;

		public double zValue;

		public ShiftCoordinate enumShiftCoordinate;

		public double x_pos_offset;

		public double y_pos_offset;

		public double r_ang_offset;

		public double rx_pos_offset;

		public double ry_pos_offset;

		public bool sendExportOK;

		public bool sendXData;

		public bool sendYData;

		public bool sendAngleData;

		public bool sendRxData;

		public bool sendRyData;

		public string pipeConFilePath = "";

		public double xCoeff;

		public double yCoeff;

		public double centerPointX;

		public int SendShiftPositions(Camera camera)
		{
			if (patterns != null && patterns.Count > 0)
			{
				PatternMatcher patternMatcher = patterns.OrderByDescending((PatternMatcher x) => x.searchedScore).FirstOrDefault();
				_ = patternMatcher.searchedPatternLocation;
				ProfinetObject profinetObject = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.shift_x);
				ProfinetObject profinetObject2 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.shift_y);
				ProfinetObject profinetObject3 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.shift_z);
				ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.shift_tx);
				ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.shift_ty);
				ProfinetObject profinetObject4 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.shift_rz);
				ProfinetObject profinetObject5 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.shift_rx);
				ProfinetObject profinetObject6 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.shift_ry);
				ProfinetObject profinetObject7 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.shift_ok);
				if (profinetObject != null && profinetObject2 != null)
				{
					try
					{
						double num = 0.0;
						double num2 = 0.0;
						double num3 = 0.0;
						if (patternMatcher.searchedPatternLocation.X == 0f && patternMatcher.searchedPatternLocation.Y == 0f)
						{
							UpdateErrorInfo.ShowOnRunInfo("Patern Konumu Bulunamadı !", clearBeforeText: true, isFault: true);
							return 0;
						}
						if (patternMatcher.searchedPatternAngle > 180.0)
						{
							num3 = patternMatcher.searchedPatternAngle - 360.0 - patternMatcher.modelAngle;
						}
						else
						{
							num3 = ((!(model.models[0].angle < -180.0)) ? (patternMatcher.searchedPatternAngle - patternMatcher.modelAngle) : (model.models[0].angle + 360.0 - model.modelDefineAngle));
						}
						if (angleReversed)
						{
							num3 *= -1.0;
						}
						if (mPoints == null)
						{
							return 0;
						}
						_ = patternMatcher.modelcenterPoint;
						switch (enumShiftCoordinate)
						{
						case ShiftCoordinate.absolute:
							num = mPoints[0].X;
							num2 = mPoints[0].Y;
							break;
						case ShiftCoordinate.relative:
							num = (double)patternMatcher.modelcenterPoint.X - mPoints[0].X;
							num2 = mPoints[0].Y - (double)patternMatcher.modelcenterPoint.Y;
							break;
						}
						if (xReversed)
						{
							num *= -1.0;
						}
						if (yReversed)
						{
							num2 *= -1.0;
						}
						if (r_ang_offset != 0.0)
						{
							num3 += r_ang_offset;
						}
						num *= xCoeff;
						num2 *= yCoeff;
						UpdateErrorInfo.ShowOnRunInfo("Shift X: " + num + " Sift Y : " + num2 + "Angle :" + patternMatcher.searchedPatternAngle, clearBeforeText: false, isFault: false);
						Form1.isPLCDataSending = true;
						Communication.isProfinetReadyToSend();
						try
						{
							if (profinetObject != null && sendXData)
							{
								Communication.plc.Write(profinetObject.address, num);
							}
							if (profinetObject2 != null && sendYData)
							{
								Communication.plc.Write(profinetObject2.address, num2);
							}
							if (profinetObject3 != null && zValue != 0.0)
							{
								Communication.plc.Write(profinetObject3.address, zValue);
							}
							if (profinetObject4 != null && sendAngleData)
							{
								Communication.plc.Write(profinetObject4.address, num3);
							}
							if (profinetObject5 != null && sendRxData)
							{
								Communication.plc.Write(profinetObject5.address, rx_pos_offset);
							}
							if (profinetObject6 != null && sendRyData)
							{
								Communication.plc.Write(profinetObject6.address, ry_pos_offset);
							}
							if (profinetObject7 != null && sendExportOK)
							{
								Communication.plc.Write(profinetObject7.address, true);
							}
						}
						catch (Exception ex)
						{
							UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: true, isFault: true);
						}
						DahsBoardForm.dashBoardForm.lblShiftX.Text = "Shift X : " + num;
						DahsBoardForm.dashBoardForm.lblShiftY.Text = "Shift Y : " + num2;
						if (DahsBoardForm.dashBoardForm.lblShiftZ != null) DahsBoardForm.dashBoardForm.lblShiftZ.Text = "Shift Z : " + zValue;
						DahsBoardForm.dashBoardForm.lblShiftRZ.Text = "Shift RZ : " + num3;
						Form1.isPLCDataSending = false;
						mPoints = null;
						return 1;
					}
					catch (Exception ex2)
					{
						UpdateErrorInfo.ShowOnRunInfo(ex2.Message, clearBeforeText: true, isFault: true);
						return 0;
					}
				}
				UpdateErrorInfo.ShowOnRunInfo("Shift Adresleri belirtilmemiş !", clearBeforeText: true, isFault: true);
				return 0;
			}
			if (model != null && model.models != null && model.models.Length != 0)
			{
				int num4 = StartMeasurement.listCameras.FindIndex((Camera x) => x.camInfo.name == model.whichCamera.name);
				if (num4 == -1)
				{
					return 0;
				}
				ProfinetObject profinetObject8 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.shift_x);
				ProfinetObject profinetObject9 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.shift_y);
				ProfinetObject profinetObject10 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.shift_z);
				ProfinetObject profinetObject11 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.shift_rx);
				ProfinetObject profinetObject12 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.shift_ry);
				ProfinetObject profinetObject13 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.shift_rz);
				ProfinetObject profinetObject14 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.rz_angle_offset);
				ProfinetObject profinetObject15 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.shift_ok);
				if (model.executeCircleMarker)
				{
					if (string.IsNullOrEmpty(pipeConFilePath))
					{
						UpdateErrorInfo.ShowOnRunInfo("Boru Bağlantı Yolu Dosyası bulunamadı !...", clearBeforeText: false, isFault: false);
						return 0;
					}
					if (model.bestModels == null)
					{
						return 0;
					}
					model.bestModels = model.bestModels.OrderByDescending((ModelFinder.ModelInfo x) => x.center_x).ToArray();
					List<PipeConnection> list = new List<PipeConnection>();
					list = LoadConnections(pipeConFilePath);
					if (list == null || list.Count == 0)
					{
						UpdateErrorInfo.ShowOnRunInfo("Boru Bağlantı dosyasında sorun. Eşleşmeler Okunamadı !...", clearBeforeText: false, isFault: false);
						return 0;
					}
					int num5 = new List<int>
					{
						list.Max((PipeConnection x) => x.From),
						list.Max((PipeConnection x) => x.To)
					}.Max();
					if (model.models.Length < num5)
					{
						UpdateErrorInfo.ShowOnRunInfo("Boru Bağlantıları Sayıları Eşleşmiyor !...", clearBeforeText: false, isFault: false);
						return 0;
					}
					List<RobotInfo> list2 = new List<RobotInfo>();
					List<RobotInfo> list3 = new List<RobotInfo>();
					for (int num6 = 0; num6 < list.Count; num6++)
					{
						if (model.executeCircleMarker)
						{
							PointF p = TranslatePointToWorld(model.bestModels[list[num6].From].getPointF, StartMeasurement.listCameras[num4]);
							PointF p2 = TranslatePointToWorld(model.bestModels[list[num6].To].getPointF, StartMeasurement.listCameras[num4]);
							var (pointF, rZ) = GetMidPoint(p, p2);
							list3.Add(new RobotInfo
							{
								tX = pointF.X,
								tY = pointF.Y,
								tZ = (float)zValue,
								rZ = rZ,
								dia = (float)(model.bestModels[num6].radius * 2.0)
							});
						}
						else
						{
							PointF p3 = TranslatePointToWorld(model.models[list[num6].From].getPointF, StartMeasurement.listCameras[num4]);
							PointF p4 = TranslatePointToWorld(model.models[list[num6].To].getPointF, StartMeasurement.listCameras[num4]);
							var (pointF2, rZ2) = GetMidPoint(p3, p4);
							list3.Add(new RobotInfo
							{
								tX = pointF2.X,
								tY = pointF2.Y,
								tZ = (float)zValue,
								rZ = rZ2,
								dia = (float)(model.models[num6].radius * 2.0)
							});
						}
					}
					for (int num7 = 0; num7 < model.bestModels.Length; num7++)
					{
						if (model.executeCircleMarker)
						{
							PointF pointF3 = TranslatePointToWorld(model.bestModels[num7].getPointF, StartMeasurement.listCameras[num4]);
							list2.Add(new RobotInfo
							{
								tX = pointF3.X,
								tY = pointF3.Y,
								tZ = (float)zValue,
								rZ = 0f,
								dia = (float)model.bestModels[num7].radius
							});
						}
						else
						{
							PointF pointF4 = TranslatePointToWorld(model.models[num7].getPointF, StartMeasurement.listCameras[num4]);
							list2.Add(new RobotInfo
							{
								tX = pointF4.X,
								tY = pointF4.Y,
								tZ = (float)zValue,
								rZ = 0f,
								dia = (float)model.models[num7].radius
							});
						}
					}
					list3 = list3.OrderByDescending((RobotInfo x) => x.tX).ToList();
					list2 = list2.OrderByDescending((RobotInfo x) => x.tX).ToList();
					for (int num8 = 0; num8 < list3.Count; num8++)
					{
						if (xReversed)
						{
							list3[num8].tX = list3[num8].tX * -1f;
						}
						if (yReversed)
						{
							list3[num8].tY = list3[num8].tY * -1f;
						}
						if (r_ang_offset != 0.0)
						{
							list3[num8].rZ = list3[num8].rZ + (float)r_ang_offset;
						}
						if (x_pos_offset != 0.0)
						{
							list3[num8].tX = list3[num8].tX + (float)x_pos_offset;
						}
						if (y_pos_offset != 0.0)
						{
							list3[num8].tY = list3[num8].tY + (float)y_pos_offset;
						}
					}
					for (int num9 = 0; num9 < list2.Count; num9++)
					{
						if (xReversed)
						{
							list2[num9].tX = list2[num9].tX * -1f;
						}
						if (yReversed)
						{
							list2[num9].tY = list2[num9].tY * -1f;
						}
						if (r_ang_offset != 0.0)
						{
							list2[num9].rZ = list2[num9].rZ + (float)r_ang_offset;
						}
						if (x_pos_offset != 0.0)
						{
							list2[num9].tX = list2[num9].tX + (float)x_pos_offset;
						}
						if (y_pos_offset != 0.0)
						{
							list2[num9].tY = list2[num9].tY + (float)y_pos_offset;
						}
					}
					DahsBoardForm.dashBoardForm.lblShiftX.Text = "Shift X : " + list3[0].tX;
					DahsBoardForm.dashBoardForm.lblShiftY.Text = "Shift Y : " + list3[0].tY;
					if (DahsBoardForm.dashBoardForm.lblShiftZ != null) DahsBoardForm.dashBoardForm.lblShiftZ.Text = "Shift Z : " + list3[0].tZ;
					DahsBoardForm.dashBoardForm.lblShiftRZ.Text = "Shift RZ : " + list3[0].rZ;
					Form1.isPLCDataSending = true;
					Communication.isProfinetReadyToSend();
					try
					{
						WriteRobotInfoToSeparateDBs(Communication.plc, 67, 68, 69, 70, list3);
						WriteRobotInfoToSeparateDBs(Communication.plc, 83, 84, 85, 0, list2, 82);
					}
					catch (Exception ex3)
					{
						UpdateErrorInfo.ShowOnRunInfo(ex3.Message, clearBeforeText: true, isFault: true);
					}
					Form1.isPLCDataSending = false;
					return 0;
				}
				if (model.models == null)
				{
					UpdateErrorInfo.ShowOnRunInfo("Model Bulunamadı !!!", clearBeforeText: false, isFault: false);
					return 0;
				}
				if (model.models.Length == 0)
				{
					UpdateErrorInfo.ShowOnRunInfo("Model Bulunamadı !!!", clearBeforeText: false, isFault: false);
					return 0;
				}
				double num10 = 0.0;
				double num11 = 0.0;
				double num12 = 0.0;
				PointF pointF5 = TranslatePointToWorld(model.models[0].getPointF, StartMeasurement.listCameras[num4]);
				if ((double)pointF5.X > centerPointX)
				{
					double num13 = Math.Abs((double)pointF5.X - centerPointX);
					pointF5.X += (float)(num13 * xCoeff);
				}
				else
				{
					double num14 = Math.Abs((double)pointF5.X - centerPointX);
					pointF5.X -= (float)(num14 * xCoeff);
				}
				num10 = pointF5.X;
				num11 = pointF5.Y;
				if (model.models[0].angle > 180.0)
				{
					num12 = model.models[0].angle - 360.0 - model.modelDefineAngle;
				}
				else
				{
					num12 = ((!(model.models[0].angle < -180.0)) ? (model.models[0].angle - model.modelDefineAngle) : (model.models[0].angle + 360.0 - model.modelDefineAngle));
				}
				if (angleReversed)
				{
					num12 *= -1.0;
				}
				if (xReversed)
				{
					num10 *= -1.0;
				}
				if (yReversed)
				{
					num11 *= -1.0;
				}
				if (r_ang_offset != 0.0)
				{
					num12 += r_ang_offset;
				}
				try
				{
					Form1.isPLCDataSending = true;
					Communication.isProfinetReadyToSend();
					try
					{
						if (profinetObject8 != null && sendXData)
						{
							Communication.plc.Write(profinetObject8.address, num10);
						}
						if (profinetObject9 != null && sendYData)
						{
							Communication.plc.Write(profinetObject9.address, num11);
						}
						if (profinetObject10 != null && zValue != 0.0)
						{
							Communication.plc.Write(profinetObject10.address, zValue);
						}
						if (profinetObject13 != null && sendAngleData)
						{
							Communication.plc.Write(profinetObject13.address, num12);
						}
						if (profinetObject14 != null && sendAngleData)
						{
							Communication.plc.Write(profinetObject14.address, r_ang_offset);
						}
						if (profinetObject11 != null && sendRxData)
						{
							Communication.plc.Write(profinetObject11.address, rx_pos_offset);
						}
						if (profinetObject12 != null && sendRyData)
						{
							Communication.plc.Write(profinetObject12.address, ry_pos_offset);
						}
						if (profinetObject15 != null && sendExportOK)
						{
							Communication.plc.Write(profinetObject15.address, true);
						}
					}
					catch (Exception ex4)
					{
						UpdateErrorInfo.ShowOnRunInfo(ex4.Message, clearBeforeText: true, isFault: true);
					}
					DahsBoardForm.dashBoardForm.lblShiftX.Text = "Shift X : " + num10;
					DahsBoardForm.dashBoardForm.lblShiftY.Text = "Shift Y : " + num11;
					if (DahsBoardForm.dashBoardForm.lblShiftZ != null) DahsBoardForm.dashBoardForm.lblShiftZ.Text = "Shift Z : " + zValue;
					DahsBoardForm.dashBoardForm.lblShiftRZ.Text = "Shift RZ : " + num12;
					Form1.isPLCDataSending = false;
					mPoints = null;
					return 1;
				}
				catch (Exception ex5)
				{
					UpdateErrorInfo.ShowOnRunInfo(ex5.Message, clearBeforeText: true, isFault: true);
					return 0;
				}
			}
			return 0;
		}

		public static List<PipeConnection> LoadConnections(string filePath)
		{
			List<PipeConnection> list = new List<PipeConnection>();
			foreach (string item in File.ReadLines(filePath))
			{
				if (!string.IsNullOrWhiteSpace(item))
				{
					string[] array = item.Split(':');
					if (array.Length == 2 && int.TryParse(array[0], out var result) && int.TryParse(array[1], out var result2))
					{
						list.Add(new PipeConnection
						{
							From = result,
							To = result2
						});
					}
				}
			}
			return list;
		}

		public (PointF, float ang) GetMidPoint(PointF p1, PointF p2)
		{
			double value = (double)(p1.X + p2.X) / 2.0;
			double value2 = (double)(p1.Y + p2.Y) / 2.0;
			float num = (float)AngleBetweenPoints(p1.X, p1.Y, p2.X, p2.Y);
			double num2 = 0.0;
			if (num > 180f)
			{
				num2 = 360f - num;
			}
			else
			{
				num2 = ((!(num < -180f)) ? ((double)num) : ((double)(num - 360f)));
			}
			return (new PointF((float)Math.Round(value, 3), (float)Math.Round(value2, 3)), ang: (float)num2);
		}

		public void TranslatePointsToWorld(PointF pnt, Camera cam)
		{
			double x = pnt.X;
			double y = pnt.Y;
			double ResXPtr = 0.0;
			double ResYPtr = 0.0;
			if (cam != null)
			{
				if (cam.uniformCalibration != 0)
				{
					MIL.McalTransformCoordinate(cam.uniformCalibration, 1L, x, y, ref ResXPtr, ref ResYPtr);
					mPoints = new MPoint[1];
					mPoints[0].X = ResXPtr;
					mPoints[0].Y = ResYPtr;
				}
				else
				{
					UpdateErrorInfo.ShowOnRunInfo("Cam Uniform kalibrasyon Dosyası Bulunamadı !", clearBeforeText: true, isFault: true);
				}
			}
		}

		public static void WriteRobotInfoToSeparateDBs(Plc plc, int dbX, int dbY, int dbZ, int dbR, List<RobotInfo> list, int dbDia = 0)
		{
			if (dbX != 0)
			{
				WriteFloatArray(plc, dbX, 0, list.Select((RobotInfo x) => (float)Math.Round(x.tX, 3)).ToArray());
			}
			if (dbY != 0)
			{
				WriteFloatArray(plc, dbY, 0, list.Select((RobotInfo x) => (float)Math.Round(x.tY, 3)).ToArray());
			}
			if (dbZ != 0)
			{
				WriteFloatArray(plc, dbZ, 0, list.Select((RobotInfo x) => (float)Math.Round(x.tZ, 3)).ToArray());
			}
			if (dbR != 0)
			{
				WriteFloatArray(plc, dbR, 0, list.Select((RobotInfo x) => (float)Math.Round(x.rZ, 3)).ToArray());
			}
			if (dbDia != 0)
			{
				WriteFloatArray(plc, dbDia, 0, list.Select((RobotInfo x) => (float)Math.Round(x.dia, 3)).ToArray());
			}
		}

		private static void WriteFloatArray(Plc plc, int dbNumber, int startByte, float[] values)
		{
			byte[] array = new byte[values.Length * 4];
			for (int i = 0; i < values.Length; i++)
			{
				byte[] bytes = BitConverter.GetBytes(values[i]);
				if (BitConverter.IsLittleEndian)
				{
					Array.Reverse(bytes);
				}
				Array.Copy(bytes, 0, array, i * 4, 4);
			}
			plc.WriteBytes(DataType.DataBlock, dbNumber, startByte, array);
		}

		public PointF TranslatePointToWorld(PointF pnt, Camera cam)
		{
			double x = pnt.X;
			double y = pnt.Y;
			PointF result = default;
			double ResXPtr = 0.0;
			double ResYPtr = 0.0;
			if (cam != null)
			{
				if (cam.tsai_calibration != 0)
				{
					MIL.McalTransformCoordinate(cam.tsai_calibration, 1L, x, y, ref ResXPtr, ref ResYPtr);
					result.X = (float)ResXPtr;
					result.Y = (float)ResYPtr;
				}
				else if (cam.uniformCalibration != 0)
				{
					MIL.McalTransformCoordinate(cam.uniformCalibration, 1L, x, y, ref ResXPtr, ref ResYPtr);
					result.X = (float)ResXPtr;
					result.Y = (float)ResYPtr;
				}
				else
				{
					UpdateErrorInfo.ShowOnRunInfo("Cam Uniform kalibrasyon Dosyası Bulunamadı !", clearBeforeText: true, isFault: true);
				}
			}
			return result;
		}

		public PointF[] TranslatePointsToWorld2(PointF[] pnts, Camera cam)
		{
			double[] array = new double[pnts.Length];
			double[] array2 = new double[pnts.Length];
			for (int i = 0; i < pnts.Length; i++)
			{
				array[i] = pnts[i].X;
				array2[i] = pnts[i].Y;
			}
			double[] array3 = new double[pnts.Length];
			double[] array4 = new double[pnts.Length];
			PointF[] array5 = new PointF[pnts.Length];
			if (cam != null)
			{
				if (cam.tsai_calibration != 0)
				{
					MIL.McalTransformCoordinate3dList(cam.tsai_calibration, 33554432L, 33554432L, pnts.Length, array, array2, MIL.M_NULL, array3, array4, MIL.M_NULL, 268435456L);
				}
				else
				{
					UpdateErrorInfo.ShowOnRunInfo("Cam Uniform kalibrasyon Dosyası Bulunamadı !", clearBeforeText: true, isFault: true);
				}
				for (int j = 0; j < array5.Length; j++)
				{
					array5[j] = new PointF((float)array3[j], (float)array4[j]);
				}
			}
			return array5;
		}

		public void TranslateRelativeCoordSystem(Camera cam, double shift_angle, double shift_x, double shift_y)
		{
			if (mPoints == null)
			{
				return;
			}
			double Param1Ptr = 0.0;
			double Param2Ptr = 0.0;
			double Param3Ptr = 0.0;
			if (cam != null)
			{
				if (cam.uniformCalibration != 0)
				{
					MIL.McalRelativeOrigin(cam.uniformCalibration, mPoints[0].X, mPoints[0].Y, (long)MIL.M_NULL, shift_angle, 256L);
					MIL.McalRelativeOrigin(cam.uniformCalibration, shift_x, shift_y, (long)MIL.M_NULL, 0.0, 512L);
					MIL.McalGetCoordinateSystem(cam.uniformCalibration, 0L, 16777216L, 1L, MIL.M_NULL, ref Param1Ptr, ref Param2Ptr, ref Param3Ptr, MIL.M_NULL);
					mPoints[0].X = Param1Ptr;
					mPoints[0].Y = Param2Ptr;
					UpdateErrorInfo.ShowOnRunInfo("Translated X : " + Param1Ptr + "  Translated Y : " + Param2Ptr, clearBeforeText: false, isFault: false);
					cam.CameraCalibRestoreUniform("CAL\\CamUniformCalib_" + cam.camInfo.serial + ".MCAL");
				}
				else
				{
					UpdateErrorInfo.ShowOnRunInfo("Cam Uniform kalibrasyon Dosyası Bulunamadı !", clearBeforeText: true, isFault: true);
				}
			}
		}

		public static double AngleBetweenPoints(double x1, double y1, double x2, double y2)
		{
			double x3 = x2 - x1;
			double num = Math.Atan2(y2 - y1, x3) * (180.0 / Math.PI);
			if (num < 0.0)
			{
				num += 360.0;
			}
			return num;
		}
	}
}
