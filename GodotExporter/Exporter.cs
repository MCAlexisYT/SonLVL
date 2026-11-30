using System.Collections.Generic;
using SonicRetro.SonLVL.API;
using System;
using System.Drawing;
using SonicRetro.SonLVL.GodotExporter.scene;
using System.IO;
using System.Windows.Forms;
using SonicRetro.SonLVL.API.XMLDef;

namespace SonicRetro.SonLVL.GodotExporter
{
	public static class Exporter
	{
		public static string GodotProjectRoot;

		// format: key: object definition, value: scene path (relative to GodotProjectRoot)
		public static Dictionary<ObjectDefinition, string> ObjPaths;

		public static void Export()
		{
			SceneExternalDependency object_script = new SceneExternalDependency
			{
				Type = "GDScript",
				ID = "SonLVLObject",
				Path = "res://Scripts/Misc/SonLVLObject.gd"
			};
			SceneExternalDependency player_scene = new SceneExternalDependency
			{
				Type = "PackedScene",
				ID = "PlayerScene",
				Path = "res://Entities/MainObjects/Player.tscn"
			};
			SceneExternalDependency ring_scene = new SceneExternalDependency
			{
				Type = "PackedScene",
				ID = "RingScene",
				Path = "res://Entities/Items/Ring.tscn"
			};

			SceneInternalResource level_script = new SceneInternalResource
			{
				Type = "GDScript",
				ID = "InternalLevelScript",
				KVs = new Dictionary<string, Variant>
					{
						{"script/source", Variant.FromPrimitive(@"
#####################################
extends Node2D

@export var object_converters: Dictionary[int, SonLVLObjectConverter] = {}
var nodes: Array[SonLVLObject] = []

func _for_children_recursive(node: Node, callback := Callable()) -> void:
	callback.call(node)
	for child in node.get_children():
		_for_children_recursive(child, callback)

func _ready() -> void:
	_for_children_recursive(self, func(node: Node):
		if node is SonLVLObject:
			nodes.append(node)
	)
	for entry in nodes:
		if object_converters.has(entry.id):
			var new_node = object_converters[entry.id].convert(entry)
			new_node.global_position = entry.global_position
			entry.add_sibling(new_node)
			entry.queue_free()
		else:
			printerr(
				""Attempted to convert object of unknown type %s at position Vector2(%s, %s)!"" \
				% [
					entry.id,
					entry.global_position.x,
					entry.global_position.y
				]
			)
#####################################
						")}
					}
			};

			Scene scene = new Scene
			{
				RootNode = new SceneNode
				{
					Type = "Node2D",
					Name = "LevelGeo",
					KVs =
					{
						{"script", Variant.FromInternalResource(level_script) }
					}
				},
				Resources = new List<SceneInternalResource>
				{
					level_script
				},
				ExternalDependencies = new List<SceneExternalDependency>
				{
					object_script,
					player_scene,
					ring_scene
				}
			};

			TileSetProxy tileset = TileSetProxy.FromAllChunks();

			SceneInternalResource[] tileset_resources = tileset.ToResource("tileset");
			scene.Resources.AddRange(tileset_resources);

			TileMapLayerProxy background = new TileMapLayerProxy
			{
				TileSet = tileset_resources[0],
			};

			TileMapLayerProxy foreground = new TileMapLayerProxy
			{
				TileSet = tileset_resources[0],
			};

			TileMapLayerProxy priority_foreground = new TileMapLayerProxy
			{
				TileSet = tileset_resources[0],
			};

			#region generate tiles

			for (int iX = 0; iX < LevelData.BGWidth; iX++)
			{
				for (int iY = 0; iY < LevelData.BGHeight; iY++)
				{
					background.Tiles[new Point(iX, iY)] = new TileMapLayerProxy.TileMapCell
					{
						source_id = 2,
						coord_x = 0,
						coord_y = (short)LevelData.Layout.BGLayout[iX, iY],
						alternative_tile = 0,
					};
				}
			}
			for (int iX = 0; iX < LevelData.FGWidth; iX++)
			{
				for (int iY = 0; iY < LevelData.FGHeight; iY++)
				{
					foreground.Tiles[new Point(iX, iY)] = new TileMapLayerProxy.TileMapCell
					{
						source_id = 0,
						coord_x = 0,
						coord_y = (short)LevelData.Layout.FGLayout[iX, iY],
						alternative_tile = 0,
					};
					priority_foreground.Tiles[new Point(iX, iY)] = new TileMapLayerProxy.TileMapCell
					{
						source_id = 0,
						coord_x = 0,
						coord_y = (short)LevelData.Layout.FGLayout[iX, iY],
						alternative_tile = 0,
					};
				}
			}

			scene.Nodes.Add(background.ToNode("background"));
			scene.Nodes.Add(foreground.ToNode("foreground"));
			scene.Nodes.Add(priority_foreground.ToNode("priority_foreground"));

			#endregion

			#region rings

			scene.Nodes.Add(new SceneNode
			{
				Type = "Node2D",
				Name = "Rings"
			});
			int i = 0;
			foreach (RingEntry ring in LevelData.Rings)
			{
				scene.Nodes.Add(new SceneNode
				{
					Type = "Node2D",
					Instance = ring_scene,
					KVs = new Dictionary<string, Variant>
					{
						{"position", Variant.FromPoint(new Point(ring.X, ring.Y))}
					},
					Parent = "Rings",
					Name = "Ring" + i.ToString()
				});
				i++;
			}

			#endregion

			#region objects

			// the game will handle converting objects to their respective instances when loading a level
			scene.Nodes.Add(new SceneNode
			{
				Type = "Node2D",
				Name = "Objects"
			});
			i = 0;
			foreach (ObjectEntry entry in LevelData.Objects)
			{
				scene.Nodes.Add(new SceneNode
				{
					Type = "SonLVLObject",
					KVs = new Dictionary<string, Variant>
					{
						{"position", Variant.FromPoint(new Point(entry.X, entry.Y)) },
						{"id", Variant.FromPrimitive(entry.ID) },
						{"subtype", Variant.FromPrimitive(entry.SubType) },
						{"flip_x", Variant.FromPrimitive(entry.XFlip) },
						{"flip_y", Variant.FromPrimitive(entry.YFlip) },
						{"script", Variant.FromExternalDependency(object_script) }
					},
					Parent = "Objects",
					Name = "Object" + i.ToString()
				});
				i++;
			}

			#endregion

			string str = scene.ToString();

			File.WriteAllText(Path.Combine(GodotProjectRoot.Remove(GodotProjectRoot.Length - "project.godot".Length), LevelData.Level.ExportScenePath), str);
        }
    }
}