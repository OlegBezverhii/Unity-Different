using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace UnityDiff.UnityFiles
{
	public static class ConfigDumper
	{
		public static string DumpCommParameters(string xml)
		{
			XDocument doc = XDocument.Parse(xml);
			var cp = doc.Root.Element("commParameters");
			if (cp == null) return "";

			string result = "";
			var plcAddr = cp.Element("PLCAddress");
			if (plcAddr != null)
				result += string.Format("PLCAddress:\t{0}\tmedia={1}\ttimeout={2}\tnbTries={3}\thighSpeed={4}\n",
					(string)plcAddr.Attribute("address") ?? "",
					(string)plcAddr.Attribute("media") ?? "",
					(string)plcAddr.Attribute("timeout") ?? "",
					(string)plcAddr.Attribute("nbTries") ?? "",
					(string)plcAddr.Attribute("highSpeed") ?? "");

			var simAddr = cp.Element("simulatorAddress");
			if (simAddr != null)
				result += string.Format("Simulator:\t{0}\tmedia={1}\ttimeout={2}\n",
					(string)simAddr.Attribute("address") ?? "",
					(string)simAddr.Attribute("media") ?? "",
					(string)simAddr.Attribute("timeout") ?? "");

			var bw = cp.Element("bandwith");
			if (bw != null)
				result += string.Format("Bandwidth:\tanimation={0}\tPLCMonitor={1}\tPLCScreen={2}\tdiagnostic={3}\n",
					(string)bw.Attribute("animation") ?? "",
					(string)bw.Attribute("PLCMonitor") ?? "",
					(string)bw.Attribute("PLCScreen") ?? "",
					(string)bw.Attribute("diagnostic") ?? "");

			return result;
		}

		public static string DumpPLCConfig(string xml)
		{
			XDocument doc = XDocument.Parse(xml);
			var ioConf = doc.Root.Element("IOConf");
			if (ioConf == null) return "";

			string result = "";
			var plc = ioConf.Element("PLC");
			if (plc != null)
			{
				result += string.Format("PLC: autoRun={0}\tMWInitZero={1}\tColdStartOnly={2}\n",
					(string)plc.Attribute("autoRun") ?? "",
					(string)plc.Attribute("MWInitZero") ?? "",
					(string)plc.Attribute("ColdStartOnly") ?? "");

				var partItem = plc.Element("partItem");
				if (partItem != null)
					result += string.Format("CPU: {0}\t{1}\t{2}\tver={3}\n",
						(string)partItem.Attribute("family") ?? "",
						(string)partItem.Attribute("partNumber") ?? "",
						(string)partItem.Attribute("vendorName") ?? "",
						(string)partItem.Attribute("version") ?? "");

				var equipInfo = plc.Element("equipInfo");
				if (equipInfo != null)
					result += string.Format("Topo: {0}\tposition={1}\n",
						(string)equipInfo.Attribute("topoAddress") ?? "",
						(string)equipInfo.Attribute("position") ?? "");

				var config = plc.Element("configQuantum");
				if (config != null)
				{
					var cfgTable = config.Element("configTable");
					if (cfgTable != null)
					{
						var s1 = cfgTable.Element("section1");
						var s2 = cfgTable.Element("section2");
						if (s1 != null)
							result += string.Format("Memory: 0x={0}\t1x={1}\t3x={2}\tplcExecID={3}\n",
								(string)s1.Attribute("totalNum0x") ?? "",
								(string)s1.Attribute("totalNum1x") ?? "",
								(string)s1.Attribute("totalNum3x") ?? "",
								(string)s1.Attribute("plcExecID") ?? "");
						if (s2 != null)
							result += string.Format("Registers: 4x={0}\tsysBit={1}\tsysWord={2}\tCommDataConf={3}/{4}\n",
								(string)s2.Attribute("totalNum4x") ?? "",
								(string)s2.Attribute("numberSystemBit") ?? "",
								(string)s2.Attribute("numberSystemWord") ?? "",
								(string)s2.Attribute("CommDataConfNumber") ?? "",
								(string)s2.Attribute("CommDataConfLength") ?? "");
						var s7 = cfgTable.Element("section7");
						if (s7 != null)
							result += string.Format("Watchdog: {0}s\n", (string)s7.Attribute("watchDogTime") ?? "");
					}

					var ioMap = config.Element("IOMapBlock");
					if (ioMap != null)
					{
						result += "\nRacks & Slots:\n";
						foreach (var bus in ioMap.Elements("busQuantum"))
						{
							result += string.Format("  Bus: {0} ({1})\n",
								(string)bus.Attribute("busType") ?? "",
								(string)bus.Attribute("busNumber") ?? "");
							foreach (var drop in bus.Elements("dropQuantum"))
							{
								foreach (var rack in drop.Elements("rackQuantum"))
								{
									foreach (var mod in rack.Elements("moduleQuantum"))
									{
										var mp = mod.Element("partItem");
										if (mp != null)
											result += string.Format("    Slot {0}: {1} {2}\n",
												(string)mod.Element("equipInfo")?.Attribute("position") ?? "",
												(string)mp.Attribute("family") ?? "",
												(string)mp.Attribute("partNumber") ?? "");
									}
								}
							}
						}
					}
				}
			}
			return result;
		}

		private static IEnumerable<XElement> GetEthernetElements(string xml)
		{
			var doc = XDocument.Parse(xml);
			var comm = doc.Root.Element("comm");
			if (comm == null) return Enumerable.Empty<XElement>();
			var network = comm.Element("network");
			if (network == null) return Enumerable.Empty<XElement>();
			return network.Elements("ethernet");
		}

		public static List<string> GetEthernetNames(string xml)
		{
			return GetEthernetElements(xml)
				.Select(e => (string)e.Attribute("name") ?? "")
				.Where(n => !string.IsNullOrEmpty(n))
				.ToList();
		}

		public static string DumpEthernetInfo(string xml, string ethName)
		{
			foreach (var eth in GetEthernetElements(xml))
			{
				if ((string)eth.Attribute("name") != ethName) continue;
				var quantum = eth.Element("quantum");
				if (quantum == null) continue;
				var conn = quantum.Element("TCPIP10100RegularConnection");
				if (conn == null) continue;

				string result = string.Format("Ethernet: {0}\n", ethName);
				var ipConfig = conn.Element("IPConfiguration");
				if (ipConfig != null)
				{
					var net = ipConfig.Element("IPNetwork")?.Element("IPAddress");
					var mask = ipConfig.Element("mask")?.Element("IPAddress");
					var gw = ipConfig.Element("gateway")?.Element("IPAddress");
					if (net != null)
						result += string.Format("  IP: {0}.{1}.{2}.{3}\n",
							(string)net.Attribute("IP0") ?? "",
							(string)net.Attribute("IP1") ?? "",
							(string)net.Attribute("IP2") ?? "",
							(string)net.Attribute("IP3") ?? "");
					if (mask != null)
						result += string.Format("  Mask: {0}.{1}.{2}.{3}\n",
							(string)mask.Attribute("IP0") ?? "",
							(string)mask.Attribute("IP1") ?? "",
							(string)mask.Attribute("IP2") ?? "",
							(string)mask.Attribute("IP3") ?? "");
					if (gw != null)
						result += string.Format("  Gateway: {0}.{1}.{2}.{3}\n",
							(string)gw.Attribute("IP0") ?? "",
							(string)gw.Attribute("IP1") ?? "",
							(string)gw.Attribute("IP2") ?? "",
							(string)gw.Attribute("IP3") ?? "");
				}
				return result;
			}
			return "";
		}

		public static string DumpIOForEthernet(string xml, string ethName)
		{
			foreach (var eth in GetEthernetElements(xml))
			{
				if ((string)eth.Attribute("name") != ethName) continue;
				var quantum = eth.Element("quantum");
				if (quantum == null) continue;
				var conn = quantum.Element("TCPIP10100RegularConnection");
				if (conn == null) continue;
				var ioScanning = conn.Element("IOScanning");
				if (ioScanning == null) return "";

				string result = string.Format("IO Scanning ({0} lines):\n",
					ioScanning.Elements("IOSLine").Count());
				foreach (var line in ioScanning.Elements("IOSLine"))
				{
					var ip = line.Element("IPAddress");
					string ipStr = "";
					if (ip != null)
						ipStr = string.Format("{0}.{1}.{2}.{3}",
							(string)ip.Attribute("IP0") ?? "",
							(string)ip.Attribute("IP1") ?? "",
							(string)ip.Attribute("IP2") ?? "",
							(string)ip.Attribute("IP3") ?? "");
					result += string.Format("  {0,-15} {1,-30} RD:{2}({3})\tWR:{4}({5})\tTO:{6}\n",
						ipStr,
						(string)line.Attribute("description") ?? "",
						(string)line.Attribute("RDMaster") ?? "",
						(string)line.Attribute("RDCount") ?? "",
						(string)line.Attribute("WRMaster") ?? "",
						(string)line.Attribute("WRCount") ?? "",
						(string)line.Attribute("healthTimeOut") ?? "");
				}
				return result;
			}
			return "";
		}

		public static string DumpMessagingForEthernet(string xml, string ethName)
		{
			foreach (var eth in GetEthernetElements(xml))
			{
				if ((string)eth.Attribute("name") != ethName) continue;
				var quantum = eth.Element("quantum");
				if (quantum == null) continue;
				var conn = quantum.Element("TCPIP10100RegularConnection");
				if (conn == null) continue;
				var messaging = conn.Element("Messaging");
				if (messaging == null) return "";

				string result = string.Format("Messaging ({0} lines):\n",
					messaging.Element("Connection")?.Elements("MessLine").Count() ?? 0);
				var connection = messaging.Element("Connection");
				if (connection != null)
				{
					foreach (var ml in connection.Elements("MessLine"))
					{
						var ip = ml.Element("IPAddress");
						if (ip != null)
							result += string.Format("  {0}.{1}.{2}.{3}  access={4}\n",
								(string)ip.Attribute("IP0") ?? "",
								(string)ip.Attribute("IP1") ?? "",
								(string)ip.Attribute("IP2") ?? "",
								(string)ip.Attribute("IP3") ?? "",
								(string)ml.Attribute("access") ?? "");
					}
				}
				return result;
			}
			return "";
		}

		public static string DumpNetwork(string xml)
		{
			string result = "";
			var eths = GetEthernetElements(xml);
			if (!eths.Any()) return result;

			foreach (var eth in eths)
			{
				string ethName = (string)eth.Attribute("name") ?? "";
				var quantum = eth.Element("quantum");
				if (quantum == null) continue;
				var conn = quantum.Element("TCPIP10100RegularConnection");
				if (conn == null) continue;

				var ipConfig = conn.Element("IPConfiguration");
				if (ipConfig != null)
				{
					var net = ipConfig.Element("IPNetwork")?.Element("IPAddress");
					var mask = ipConfig.Element("mask")?.Element("IPAddress");
					var gw = ipConfig.Element("gateway")?.Element("IPAddress");
					result += string.Format("\nEthernet: {0}\n", ethName);
					if (net != null)
						result += string.Format("  IP: {0}.{1}.{2}.{3}\n",
							(string)net.Attribute("IP0") ?? "",
							(string)net.Attribute("IP1") ?? "",
							(string)net.Attribute("IP2") ?? "",
							(string)net.Attribute("IP3") ?? "");
					if (mask != null)
						result += string.Format("  Mask: {0}.{1}.{2}.{3}\n",
							(string)mask.Attribute("IP0") ?? "",
							(string)mask.Attribute("IP1") ?? "",
							(string)mask.Attribute("IP2") ?? "",
							(string)mask.Attribute("IP3") ?? "");
					if (gw != null)
						result += string.Format("  Gateway: {0}.{1}.{2}.{3}\n",
							(string)gw.Attribute("IP0") ?? "",
							(string)gw.Attribute("IP1") ?? "",
							(string)gw.Attribute("IP2") ?? "",
							(string)gw.Attribute("IP3") ?? "");
				}

				var ioScanning = conn.Element("IOScanning");
				if (ioScanning != null)
				{
					result += string.Format("  IO Scanning ({0} lines):\n",
						ioScanning.Elements("IOSLine").Count());
					foreach (var line in ioScanning.Elements("IOSLine"))
					{
						var ip = line.Element("IPAddress");
						string ipStr = "";
						if (ip != null)
							ipStr = string.Format("{0}.{1}.{2}.{3}",
								(string)ip.Attribute("IP0") ?? "",
								(string)ip.Attribute("IP1") ?? "",
								(string)ip.Attribute("IP2") ?? "",
								(string)ip.Attribute("IP3") ?? "");
						result += string.Format("    {0,-15} {1,-30} RD:{2}({3})\tWR:{4}({5})\tTO:{6}\n",
							ipStr,
							(string)line.Attribute("description") ?? "",
							(string)line.Attribute("RDMaster") ?? "",
							(string)line.Attribute("RDCount") ?? "",
							(string)line.Attribute("WRMaster") ?? "",
							(string)line.Attribute("WRCount") ?? "",
							(string)line.Attribute("healthTimeOut") ?? "");
					}
				}

				var messaging = conn.Element("Messaging");
				if (messaging != null)
				{
					var mlCount = messaging.Element("Connection")?.Elements("MessLine").Count() ?? 0;
					result += string.Format("  Messaging ({0} lines):\n", mlCount);
					var connection = messaging.Element("Connection");
					if (connection != null)
					{
						foreach (var ml in connection.Elements("MessLine"))
						{
							var ip = ml.Element("IPAddress");
							if (ip != null)
								result += string.Format("    {0}.{1}.{2}.{3}  access={4}\n",
									(string)ip.Attribute("IP0") ?? "",
									(string)ip.Attribute("IP1") ?? "",
									(string)ip.Attribute("IP2") ?? "",
									(string)ip.Attribute("IP3") ?? "",
									(string)ml.Attribute("access") ?? "");
						}
					}
				}
			}
			return result;
		}

		public static string DumpProjectInfo(string xml)
		{
			XDocument doc = XDocument.Parse(xml);
			var root = doc.Root;
			string result = "";

			var fh = root.Element("fileHeader");
			if (fh != null)
				result += string.Format("File: {0} {1} {2}\n",
					(string)fh.Attribute("company") ?? "",
					(string)fh.Attribute("product") ?? "",
					(string)fh.Attribute("dateTime") ?? "");

			var ch = root.Element("contentHeader");
			if (ch != null)
				result += string.Format("Project: {0}  version={1}  {2}\n",
					(string)ch.Attribute("name") ?? "",
					(string)ch.Attribute("version") ?? "",
					(string)ch.Attribute("dateTime") ?? "");

			return result;
		}

		public static List<IOSLineRow> ParseIOScanning(string xml)
		{
			return ParseIOScanning(xml, null);
		}

		public static List<IOSLineRow> ParseIOScanning(string xml, string ethNameFilter)
		{
			var rows = new List<IOSLineRow>();
			if (string.IsNullOrEmpty(xml)) return rows;

			try
			{
				foreach (var eth in GetEthernetElements(xml))
				{
					string currentEthName = (string)eth.Attribute("name") ?? "";
					if (!string.IsNullOrEmpty(ethNameFilter) && currentEthName != ethNameFilter)
						continue;

					var quantum = eth.Element("quantum");
					if (quantum == null) continue;
					var conn = quantum.Element("TCPIP10100RegularConnection");
					if (conn == null) continue;
					var ioScanning = conn.Element("IOScanning");
					if (ioScanning == null) continue;

					foreach (var line in ioScanning.Elements("IOSLine"))
					{
						var ip = line.Element("IPAddress");
						string ipStr = "";
						if (ip != null)
							ipStr = string.Format("{0}.{1}.{2}.{3}",
								(string)ip.Attribute("IP0") ?? "0",
								(string)ip.Attribute("IP1") ?? "0",
								(string)ip.Attribute("IP2") ?? "0",
								(string)ip.Attribute("IP3") ?? "0");

						rows.Add(new IOSLineRow
						{
							IP = ipStr,
							Description = (string)line.Attribute("description") ?? "",
							RDMaster = (string)line.Attribute("RDMaster") ?? "",
							RDCount = (string)line.Attribute("RDCount") ?? "",
							WRMaster = (string)line.Attribute("WRMaster") ?? "",
							WRCount = (string)line.Attribute("WRCount") ?? "",
							HealthTimeOut = (string)line.Attribute("healthTimeOut") ?? "",
							RepRate = (string)line.Attribute("repRate") ?? "",
							Status = ElementCompareStatus.NoChanges
						});
					}
				}
			}
			catch { }
			return rows;
		}

		public static string DumpLogicConf(string xml)
		{
			XDocument doc = XDocument.Parse(xml);
			var lc = doc.Root.Element("logicConf");
			if (lc == null) return "";

			string result = "";
			foreach (var res in lc.Elements("resource"))
			{
				result += string.Format("Controller: {0} ({1})\n",
					(string)res.Attribute("resName") ?? "",
					(string)res.Attribute("resIdent") ?? "");

				foreach (var task in res.Elements("taskDesc"))
				{
					result += string.Format("  Task: {0}  type={1}  maxExecTime={2}s\n",
						(string)task.Attribute("task") ?? "",
						(string)task.Attribute("taskType") ?? "",
						(string)task.Attribute("maxExecTime") ?? "");

					foreach (var sec in task.Elements("sectionDesc"))
					{
						result += string.Format("    #{0} {1}  {2}\n",
							(string)sec.Attribute("SectionOrder") ?? "",
							(string)sec.Attribute("name") ?? "",
							(string)sec.Attribute("activationCondition") ?? "");
					}
				}
			}
			return result;
		}

		public static string DumpDDTSources(string xml)
		{
			XDocument doc = XDocument.Parse(xml);
			string result = "";
			foreach (var ddt in doc.Root.Elements("DDTSource"))
			{
				string name = (string)ddt.Attribute("DDTName") ?? "";
				string ver = (string)ddt.Attribute("version") ?? "";
				result += string.Format("{0}  v{1}\n", name, ver);

				var structure = ddt.Element("structure");
				if (structure != null)
				{
					foreach (var v in structure.Elements("variables"))
						result += string.Format("  {0}: {1}\n",
							(string)v.Attribute("name") ?? "",
							(string)v.Attribute("typeName") ?? "");
				}
				var arr = ddt.Element("array");
				if (arr != null)
					result += string.Format("  array: {0}\n", arr.Value);
			}
			return result;
		}

		public static string DumpEFBSources(string xml)
		{
			XDocument doc = XDocument.Parse(xml);
			string result = "";
			foreach (var efb in doc.Root.Elements("EFBSource"))
			{
				string name = (string)efb.Attribute("nameOfEFBType") ?? "";
				string ver = (string)efb.Attribute("version") ?? "";
				string comment = (string)efb.Element("comment") ?? "";
				result += string.Format("{0}  v{1}\n", name, ver);
				if (!string.IsNullOrEmpty(comment))
					result += string.Format("  {0}\n", comment);

				var ext = efb.Element("ExternalToolsOnly");
				if (ext != null)
				{
					result += DumpFBParams(ext.Element("inputParameters"), "  Input");
					result += DumpFBParams(ext.Element("outputParameters"), "  Output");
					result += DumpFBParams(ext.Element("inOutParameters"), "  InOut");
					result += DumpFBParams(ext.Element("publicLocalVariables"), "  Public");
					result += DumpFBParams(ext.Element("privateLocalVariables"), "  Private");
				}
			}
			return result;
		}

		private static string DumpFBParams(XElement container, string label)
		{
			if (container == null) return "";
			string result = "";
			foreach (var v in container.Elements("variables"))
				result += string.Format("    {0}: {1} ({2})\n",
					label,
					(string)v.Attribute("name") ?? "",
					(string)v.Attribute("typeName") ?? "");
			return result;
		}
	}
}
