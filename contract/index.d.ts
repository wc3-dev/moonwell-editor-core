// Written by tools/MoonwellEditor.Contract of moonwell-editor-core from its C# types. Do not edit it.

/** Each subject's messages. On the wire a message is named by both: `objects.tree`. */
export type Bridge = {
  /** The user's settings, hotkeys and themes, and what the editor remembers. The page reads and edits the files' texts itself, as it keeps their comments. */
  settings: {
    commands: {
      files: { args: Record<string, never>; answer: SettingsFiles };
      forgetMap: { args: ForgetMapArgs; answer: RecentMap[] };
      keep: { args: KeepArgs; answer: null };
      recentMaps: { args: Record<string, never>; answer: RecentMap[] };
      show: { args: ShowArgs; answer: null };
      write: { args: WriteArgs; answer: null };
    };
    tells: Record<never, never>;
    events: {
      changed: SettingsChange;
    };
    files: Record<never, never>;
    errors: SettingsError;
  };
  /** The window the page shows in, whose title bar the page draws, and the program it is of. In a browser there is no window: its state is null, and the page asks nothing of it. */
  window: {
    commands: {
      about: { args: Record<string, never>; answer: About };
      close: { args: Record<string, never>; answer: null };
      closeNow: { args: Record<string, never>; answer: null };
      colors: { args: WindowColors; answer: null };
      hold: { args: Record<string, never>; answer: null };
      maximize: { args: Record<string, never>; answer: null };
      minimize: { args: Record<string, never>; answer: null };
      painted: { args: Record<string, never>; answer: null };
      scale: { args: ScaleArgs; answer: null };
      state: { args: Record<string, never>; answer: WindowState | null };
    };
    tells: Record<never, never>;
    events: {
      changed: WindowState;
      closing: Record<string, never>;
    };
    files: Record<never, never>;
    errors: never;
  };
  /** The game's standard data, loaded in the background from the Warcraft III folder. A map can be opened once it is there. */
  gameData: {
    commands: {
      choices: { args: Record<string, never>; answer: Record<string, ChoiceList> };
      choose: { args: Record<string, never>; answer: GameDataState };
      state: { args: Record<string, never>; answer: GameDataState };
    };
    tells: Record<never, never>;
    events: {
      changed: GameDataState;
    };
    files: Record<never, never>;
    errors: GameDataError | DialogError;
  };
  /** The game's and the open map's pictures and models, which the page loads by address. */
  assets: {
    commands: {
      list: { args: ListArgs; answer: string[] };
    };
    tells: Record<never, never>;
    events: Record<never, never>;
    files: {
      file: FileArgs;
      icon: IconArgs;
    };
    errors: never;
  };
  /** The open map itself: opening, saving, undo and redo. What is in the map belongs to the other subjects. */
  map: {
    commands: {
      ask: { args: AskArgs; answer: string | null };
      current: { args: Record<string, never>; answer: CurrentMap | null };
      open: { args: OpenArgs; answer: MapInfo };
      redo: { args: Record<string, never>; answer: boolean };
      reload: { args: ReloadArgs; answer: MapInfo };
      save: { args: Record<string, never>; answer: SaveReport };
      startup: { args: Record<string, never>; answer: string | null };
      undo: { args: Record<string, never>; answer: boolean };
    };
    tells: Record<never, never>;
    events: {
      changed: MapState;
    };
    files: Record<never, never>;
    errors: MapError | DialogError;
  };
  /** The open map's objects, of the seven kinds. */
  objects: {
    commands: {
      copy: { args: CopyArgs; answer: string };
      create: { args: CreateArgs; answer: string };
      delete: { args: ObjectArgs; answer: null };
      nextId: { args: ObjectArgs; answer: string };
      object: { args: ObjectArgs; answer: ObjectView };
      set: { args: SetArgs; answer: null };
      tree: { args: KindArgs; answer: TreeEntry[] };
      usedBy: { args: ObjectArgs; answer: ObjectUser[] };
    };
    tells: Record<never, never>;
    events: Record<never, never>;
    files: Record<never, never>;
    errors: ObjectsError;
  };
  /** The open map's terrain and the things placed on it, as the map view draws them. */
  terrain: {
    commands: {
      scene: { args: ViewArgs; answer: Scene };
      things: { args: ViewArgs; answer: PlacedThing[] };
    };
    tells: Record<never, never>;
    events: Record<never, never>;
    files: {
      ground: GroundArgs;
      pathing: Record<string, never>;
    };
    errors: never;
  };
  /** The open map's triggers. */
  triggers: {
    commands: {
      add: { args: AddItemArgs; answer: number };
      addFunction: { args: AddFunctionArgs; answer: string };
      addVariable: { args: AddVariableArgs; answer: number };
      cards: { args: CategoryArgs; answer: CardView[] };
      catalog: { args: Record<string, never>; answer: CatalogView };
      changeFunction: { args: ChangeFunctionArgs; answer: null };
      choices: { args: FunctionArgs; answer: ParameterChoices };
      copyFunction: { args: FunctionArgs; answer: null };
      delete: { args: ItemArgs; answer: null };
      deleteFunction: { args: FunctionArgs; answer: null };
      enableFunction: { args: EnableFunctionArgs; answer: null };
      move: { args: MoveItemArgs; answer: null };
      moveFunction: { args: MoveFunctionArgs; answer: string };
      pasteFunction: { args: PasteFunctionArgs; answer: string };
      rename: { args: RenameItemArgs; answer: null };
      setCode: { args: SetCodeArgs; answer: null };
      setFolded: { args: SetFoldedArgs; answer: null };
      setHeader: { args: SetHeaderArgs; answer: null };
      setOptions: { args: SetOptionsArgs; answer: null };
      setParameter: { args: SetParameterArgs; answer: null };
      setPlaces: { args: SetPlacesArgs; answer: null };
      setVariable: { args: SetVariableArgs; answer: null };
      tree: { args: Record<string, never>; answer: TriggerTree };
      trigger: { args: ItemArgs; answer: TriggerView };
      variable: { args: ItemArgs; answer: VariableView };
    };
    tells: Record<never, never>;
    events: Record<never, never>;
    files: Record<never, never>;
    errors: TriggersError;
  };
};

/** Every code a message can be refused with. */
export type ErrorCode = MessageError | Bridge[keyof Bridge]["errors"];

/** What the page and the core both know of the files in the `.moonwell` folder. */
export declare const settingsRules: {
  /** The files the page may write, by their place in the folder: a name is letters, digits, spaces, dots, dashes and underscores, so it cannot leave its folder. It is a regular expression that means the same in C# and JavaScript. */
  readonly writable: string;
  /** In `settings.json`, the Warcraft III folder; missing or null for the install found. */
  readonly gameFolder: string;
  /** In `settings.json`, whether the last map opens at start. */
  readonly reopenLastMap: string;
  /** In `settings.json`, the size of the whole page in percent, one of SettingsRules.Scales. */
  readonly scale: string;
  /** The sizes the page can have, in percent. */
  readonly scales: readonly number[];
  /** The size it has when none is chosen. */
  readonly defaultScale: number;
  /** In `state.json`, the theme the page showed last, `{ id, scheme, vars }`. Its `vars` are the page's CSS variables, two of which the window takes at the next start. */
  readonly lastTheme: string;
  /** The variable of WindowColors.Gutter. */
  readonly gutterVariable: string;
  /** The variable of WindowColors.Border. */
  readonly borderVariable: string;
  /** The colours of the default theme, for the first start. */
  readonly defaultColors: WindowColors;
};

/** What both sides know about the game's players. A player is given by a number from 0, for player 1. */
export declare const playerRules: {
  /** The colours of players 1 to 24, 0xRRGGBB, as the game's own maps have them on their minimaps and, within a step, its team colour pictures. */
  readonly colors: readonly number[];
  /** The colour of the players after those, the neutral ones. */
  readonly neutralColor: number;
  /** The player who owns the hostile creeps. */
  readonly neutralHostile: number;
  /** The player who owns the critters, shops and mines. */
  readonly neutralPassive: number;
};

/** What both sides know about objects. */
export declare const objectRules: {
  /** The kinds of object, in the order of World Editor's tabs. */
  readonly kinds: readonly Kind[];
  /** The fields an object's name is in, in the order they are looked at: the first with a text is its name. A buff's name in the game is its tooltip. */
  readonly nameFields: Partial<Record<Kind, string[]>>;
  /** The kinds of the objects that a list or a reference holds. */
  readonly listKinds: Partial<Record<ListOf, Kind[]>>;
  /** The ids a new object can have, as a regular expression that means the same in C# and JavaScript: four characters from `!` to `~`, none of them a comma, as the game splits a list of objects at it (mdlsvensson, 2026-10-29). */
  readonly id: string;
};

/** How `/terrain/ground` lays its bytes out, for both sides. */
export declare const groundRules: {
  /** How far apart two corners of the ground are. */
  readonly tileSize: number;
  /** How many layers of texture each tile has room for. */
  readonly layers: number;
  /** The texture's and the piece's number of a layer that is not there. */
  readonly noLayer: number;
  /** The flag of a tile whose ground is drawn. Without it a cliff's model covers the tile, whose one layer, if any, is its blight. */
  readonly drawn: number;
  /** The flag of a tile outside the playable area or on the boundary, by its bottom left corner. */
  readonly outside: number;
  /** The flag of a tile that is a ramp's own ground. */
  readonly rampGround: number;
  /** The flag of a tile with water. */
  readonly wet: number;
  /** The flag of a tile whose water at the bottom left corner is deep enough for the shore's foam. Those of the bottom right, the top left and the top right corner follow, each twice the one before. A tile the game gives no foam has none. */
  readonly foam: number;
  /** How many quarters a tile's baked shadow has each way. */
  readonly quartersAcross: number;
};

/** What the bits of a cell in `/terrain/pathing` say, for both sides. */
export declare const pathingRules: {
  /** A cell's side. */
  readonly cellSize: number;
  /** Units cannot walk here. */
  readonly notWalkable: number;
  /** Units cannot fly here. */
  readonly notFlyable: number;
  /** Buildings cannot stand here. */
  readonly notBuildable: number;
  /** Ships cannot float here. */
  readonly notFloatable: number;
};

/** The program's version and the versions of what it runs on. */
export type About = {
  /** The program's. */
  version: string;
  /** Of the Moonwell packages it reads the game with. */
  moonwell: string;
  /** Of .NET. */
  dotNet: string;
  /** Of the WebView2 that shows the page; null when it is not known. */
  browser: string | null;
};

/** A new function, with what the game fills in for it. */
export type AddFunctionArgs = {
  /** The trigger's id. */
  trigger: number;
  /** Where it goes. */
  place: FunctionPlace;
  /** What it is. */
  kind: FunctionKind;
  /** Its name. */
  name: string;
};

/** A new category, trigger, script or comment, which gets the first free name of its kind. */
export type AddItemArgs = {
  /** What it is. */
  kind: TriggerItemKind;
  /** The id of the category it goes into, after what is there. */
  parent: number;
};

/** A new variable. */
export type AddVariableArgs = {
  /** The id of the category it goes into. */
  parent: number;
  /** What it is. */
  variable: VariableInput;
};

/** What `map.ask` takes. */
export type AskArgs = {
  /** True to ask for an archive, false for a folder. */
  archive: boolean;
};

/** What game file a field names. */
export type AssetKind = "icon" | "model" | "texture";

/** A block of a function that holds others: the actions an If does. */
export type BlockView = {
  /** Its number. */
  branch: number;
  /** Its title (Then - Actions). */
  title: string;
  /** What it holds: conditions or actions. */
  kind: FunctionKind;
  /** The functions in it. */
  functions: FunctionView[];
};

/** A camera, as the view draws and picks it. */
export type CameraMark = {
  /** Its name. */
  name: string;
  /** The name triggers use for it, `gg_cam_Intro`. */
  ref: string;
  /** The x it looks at. */
  x: number;
  /** The y it looks at. */
  y: number;
  /** Its height offset. */
  z: number;
  /** Its rotation in degrees. */
  rotation: number;
  /** Its angle of attack in degrees. */
  angleOfAttack: number;
  /** Its distance from what it looks at. */
  distance: number;
  /** Its field of view in degrees. */
  fieldOfView: number;
  /** Its roll in degrees. */
  roll: number;
  /** How far it sees. */
  farZ: number;
  /** How near it sees. */
  nearZ: number;
  /** Its pitch about itself, in degrees. */
  localPitch: number;
  /** Its yaw about itself, in degrees. */
  localYaw: number;
  /** Its roll about itself, in degrees. */
  localRoll: number;
};

/** Where a card is put. */
export type CardMove = {
  /** The item's id. */
  id: number;
  /** Its left edge. */
  x: number;
  /** Its top edge. */
  y: number;
};

/** Where a card is on its category's grid. */
export type CardPlace = {
  /** Its left edge, in the grid's units. */
  x: number;
  /** Its top edge. */
  y: number;
  /** Whether it shows only its title bar. */
  folded: boolean;
};

/** A card of a category's grid. */
export type CardView = {
  /** The item's id. */
  id: number;
  /** What it is. */
  kind: TriggerItemKind;
  /** Its name. */
  name: string;
  /** Where it is; null for one that was never moved, which the page places. */
  place: CardPlace | null;
  /** A trigger, script or comment; null for the other kinds. */
  trigger: TriggerView | null;
  /** A variable; null for the other kinds. */
  variable: VariableView | null;
  /** How many items a category has in it, at any depth; 0 for the other kinds. */
  count: number;
};

/** What the page shows of the game's functions. */
export type CatalogView = {
  /** The categories. */
  categories: FunctionCategory[];
  /** The events, conditions and actions, each kind by their full titles. */
  functions: FunctionEntry[];
  /** The types a variable can have, in the order of World Editor's dialog. */
  variableTypes: VariableType[];
};

/** A category, whose cards are on one grid. */
export type CategoryArgs = {
  /** Its id; the map's own for what is in no category. */
  category: number;
};

/** One link of an object's chain. */
export type ChainLink = {
  /** What the link is called (`Unit`, `Paladin`). */
  name: string;
  /** The object's id, or "" for a link that is not an object (the kind, a hero, a building). */
  id: string;
};

/** Another function in the place of one, with what the game fills in for it. What was in the old one goes. */
export type ChangeFunctionArgs = {
  /** The trigger's id. */
  trigger: number;
  /** The old one. */
  path: string;
  /** The new one's name. */
  name: string;
};

/** One of the things a parameter can be set to. */
export type Choice = {
  /** What the map's file then has. */
  value: string;
  /** Its name. */
  text: string;
};

/** One value of a ChoiceList. */
export type ChoiceEntry = {
  /** How the data and the object file spell it: `normal`, or for bits the flag's own value (`1`, `2`, `4`), which a field's number adds up. */
  value: string;
  /** World Editor's English label (`Normal`), or the value when the tables have none. */
  label: string;
  /** The other spellings the game's data uses for the value (`aliv` for `alive`); empty when none. */
  alternates: string[];
  /** The heading the value is listed under (a building's shadow under Buildings); null for none. */
  group: string | null;
  /** True for a bit World Editor does not list but the game's standard data uses (Extra Versions' 4): the editor does not offer or show it, and keeps it in a value that holds it (mdlsvensson, 2026-10-28). */
  hidden: boolean;
};

/** The values World Editor offers for one metadata type (`attackType`, `targetList`). */
export type ChoiceList = {
  /** True when a field holds any of the values (a comma list or bits), false for one. */
  flags: boolean;
  /** How an object file stores a field of the type: a whole number or text. */
  store: FieldStore;
  /** The values, in World Editor's order. */
  entries: ChoiceEntry[];
};

/** A cliff or ramp model on a tile. */
export type CliffPiece = {
  /** The tile's column (its bottom-left corner's). */
  column: number;
  /** The tile's row. */
  row: number;
  /** The model's game path, `Doodads\Terrain\Cliffs\CliffsBAAA0.mdx`. */
  model: string;
  /** The cliff type's number in the map's list, which picks its texture. */
  cliffType: number;
  /** The height of the tile's lowest cliff level: `(level − 2) × 128`. */
  baseZ: number;
  /** How many tiles it lies over to the right: 2 for a ramp's side that climbs that way. */
  across: number;
  /** How many tiles it lies over upward. */
  up: number;
};

/** A new custom object that is a copy of another object. */
export type CopyArgs = {
  /** Its kind. */
  kind: Kind;
  /** The object to copy, custom or standard. */
  from: string;
  /** Its id; null for the next free one. */
  id: string | null;
};

/** A new custom object. */
export type CreateArgs = {
  /** Its kind. */
  kind: Kind;
  /** The standard object it is based on. */
  baseId: string;
  /** Its id; null for the next free one. */
  id: string | null;
};

/** The open map and where it stands, for a page that was loaded again. */
export type CurrentMap = {
  /** The open map, as `map.open` gave it. */
  map: MapInfo;
  /** Where it stands. */
  state: MapState;
};

/** Why a message that asks the user for a path is refused. */
export type DialogError = "noDialogs";

/** Whether a function counts. */
export type EnableFunctionArgs = {
  /** The trigger's id. */
  trigger: number;
  /** The function. */
  path: string;
  /** False to switch it off. */
  enabled: boolean;
};

/** How an object file stores a field's value. */
export type FieldStore = "int" | "real" | "unreal" | "string";

/** The kind of value a field holds. */
export type FieldType = "int" | "float" | "bool" | "string" | "objectList" | "objectRef" | "choice";

/** One field of one object at one level, with its value. */
export type FieldView = {
  /** The field id (`uhpm`). */
  id: string;
  /** World Editor's English label. */
  label: string;
  /** The metadata's category (`stats`). */
  category: string;
  /** World Editor's sort key within the category. */
  sort: string;
  /** The kind of value. */
  type: FieldType;
  /** The key of its list of values (`gameData.choices`): a `choice` field's, or that of a text World Editor offers a list for; null for none. */
  choice: string | null;
  /** For an `objectList` or `objectRef` field, what it holds; null for other types. */
  listOf: ListOf | null;
  /** The level (variation for a doodad), from 1, for a per-level field; 0 for any other field. */
  level: number;
  /** The value shown: the map's when it changes the field, else Base. A `TRIGSTR_n` text shows the strings file's text; a real number is written as `float.ToString("R", CultureInfo.InvariantCulture)` writes it. */
  value: string;
  /** The standard value: a standard object's own, a custom object's standard base's (never the map's change to the base). Empty when there is none. */
  base: string;
  /** True when the map has a modification of the field at this level. */
  changed: boolean;
  /** True when the field is kept in the skin file. */
  skin: boolean;
  /** What is wrong with the map's value by World Editor's limits (`Above World Editor's limit of 500000.`), several joined by a space; null when nothing is or the map does not change the field. */
  warning: string | null;
  /** The standard values per graphics mode when they differ; null when they do not. */
  modes: Partial<Record<GraphicsMode, ModeValue>> | null;
  /** What game file the field names; null for none. */
  asset: AssetKind | null;
  /** The metadata's type as written (`model`, `soundLabel`), which says how World Editor shows the field; null when not known. */
  meta: string | null;
  /** An ability's data field letter as a number (`DataA` is 1), which its tooltips name it by (`<AHbz,DataA1>`); 0 for any other field. */
  data: number;
  /** The most characters World Editor's box takes for the text (a tooltip's 2048, an extended tooltip's 8191); null for none. */
  maxLength: number | null;
  /** How World Editor shows the file that Value is: by the standard objects that have it ("Paladin, Admiral Proudmoore, ..."); null when no object does, or the field holds no file. */
  fileNames: string | null;
  /** The same for Base. */
  baseFileNames: string | null;
};

/** What `/assets/file` takes: any file of the map or the game, which it gives as it is. */
export type FileArgs = {
  /** Its path as object data writes it (`units\human\Footman\Footman.mdl`). */
  path: string;
  /** The graphics mode it is shown in. */
  mode?: GraphicsMode;
  /** The letter of the tileset it is shown on, which has some files of its own; none for the plain file. */
  tileset?: string | null;
};

/** What `settings.forgetMap` takes. */
export type ForgetMapArgs = {
  /** The map's path, as `settings.recentMaps` gave it. */
  path: string;
};

/** A function or a parameter of a trigger. */
export type FunctionArgs = {
  /** The trigger's id. */
  trigger: number;
  /** Where it is in the trigger. */
  path: string;
};

/** A category of functions. */
export type FunctionCategory = {
  /** Its key in the game's file (`TC_UNIT`). */
  key: string;
  /** Its name. */
  title: string;
  /** Its icon's path in the game. */
  icon: string;
  /** False when World Editor leaves its name out of a function's title. */
  shown: boolean;
};

/** A function a trigger can have. */
export type FunctionEntry = {
  /** Its name. */
  name: string;
  /** What it is. */
  kind: FunctionKind;
  /** Its category's key; empty for none. */
  category: string;
  /** Its title after its category's: Unit - Create Units Facing Angle. */
  title: string;
  /** Its sentence. */
  sentence: SentencePart[];
  /** World Editor's hint; empty for none. */
  hint: string;
};

/** What a function of a trigger is. */
export type FunctionKind = "event" | "condition" | "action" | "call";

/** Where a function goes in a trigger. */
export type FunctionPlace = {
  /** The path of the function whose block it goes in; null for the trigger's own list. */
  parent?: string | null;
  /** The block's number; not looked at for the trigger's own list. */
  branch?: number;
  /** Its place among those of its kind there; null for the last. */
  index?: number | null;
};

/** A function in a trigger. */
export type FunctionView = {
  /** Where it is in the trigger, for the messages about it. */
  path: string;
  /** Its name in the game's list. */
  name: string;
  /** What it is. */
  kind: FunctionKind;
  /** Its name in World Editor's lists. */
  title: string;
  /** Its category's key; empty for none. */
  category: string;
  /** False when it is switched off. */
  enabled: boolean;
  /** Its sentence. */
  sentence: TextPart[];
  /** Its blocks, for a function that holds others. */
  blocks: BlockView[];
};

/** Why what needs the game's data is refused. */
export type GameDataError = "gameDataMissing" | "gameDataLoading" | "gameDataFailed";

/** Where the game's data stands. */
export type GameDataState = {
  /** The folder it is read from; null when none is chosen or found. */
  folder: string | null;
  /** True once it is there for what needs it. */
  loaded: boolean;
  /** Why it could not be loaded; null when it was, or while it loads. */
  error: string | null;
  /** Goes up with every change, so the page can drop a state older than the one it has. */
  version: number;
  /** The game's version once loaded (`3.0.1.24371`); null before. */
  game: string | null;
};

/** A graphics mode of the game, which has files and some values of its own. */
export type GraphicsMode = "sd" | "hd" | "de";

/** What `/terrain/ground` takes: a scene's ground, as long as it is one of the last few asked for. */
export type GroundArgs = {
  /** The scene's `ground`. */
  number: number;
};

/** A picture that lies on the ground, whatever its shape, with its middle under what it belongs to. */
export type GroundPicture = {
  /** The picture's path; outside Classic its `_diffuse` file, which has two more beside it, if there is one. */
  texture: string;
  /** How far it reaches each way from its middle. */
  half: number;
};

/** The map's HD water settings (World Editor's Map Options), which Reforged and Definitive Edition draw water by. */
export type HdWater = {
  /** How much of its own colour it has at the shore, 0 to 1. */
  minOpacity: number;
  /** How much in the deep, 0 to 1. */
  maxOpacity: number;
  /** How much of the sky it mirrors, 0 to 1. */
  reflectivity: number;
  /** How much light of its own it gives, 0 to 1. */
  emissivity: number;
  /** How deep it is where its edge ends, in parts of the depth the game counts by. */
  edgeSoftness: number;
  /** How strong its waves' slopes are, 0 to 1. */
  waves: number;
  /** How bright the sky it mirrors is, 0 to 1. */
  mirror: number;
  /** How far its waves lift its surface, in world units. */
  rise: number;
  /** Its colour instead of its picture's, 0xRRGGBB; null for the picture's. */
  color: number | null;
};

/** What `/assets/icon` takes: any texture, which it gives as PNG. */
export type IconArgs = {
  /** Its path as object data writes it (`ReplaceableTextures\CommandButtons\BTNFootman.blp`). */
  path: string;
  /** The graphics mode it is shown in. */
  mode?: GraphicsMode;
};

/** An item of the tree. */
export type ItemArgs = {
  /** Its id. */
  id: number;
};

/** What `settings.keep` takes, to remember for the next start. */
export type KeepArgs = {
  /** The key in `state.json`. */
  key: string;
  /** Its new value. */
  value: unknown;
};

export type Kind = "unit" | "item" | "destructable" | "doodad" | "ability" | "buff" | "upgrade";

/** A kind of object. */
export type KindArgs = {
  /** The kind. */
  kind: Kind;
};

/** The game's files to pick from for a field. */
export type ListArgs = {
  /** What the field names. */
  kind: AssetKind;
  /** The graphics mode, as some have files of their own. */
  mode: GraphicsMode;
};

/** What an object list or reference holds. */
export type ListOf = "ability" | "unit" | "item" | "upgrade" | "buff" | "object";

/** How much of the map is played on, as `war3map.w3i` has it. */
export type MapBounds = {
  /** The playable area. */
  playable: MapRect;
  /** Where the camera's target keeps to. */
  camera: MapRect;
};

/** Why a message about the open map is refused. */
export type MapError = "noMap" | "unsaved" | "changedOnDisk" | "mapFile";

/** The map's fog, as its info has it. */
export type MapFog = {
  /** 0 linear, 1 exponential, 2 exponential squared, 3 by height, 4 and 5 the two exponential ones between the start and the end. */
  style: number;
  /** How far away it begins. */
  start: number;
  /** How far away it is at its thickest. */
  end: number;
  /** How dense it is, for the exponential styles. */
  density: number;
  /** Its colour, 0xRRGGBB. */
  color: number;
  /** The height the fog by height begins at; it thickens downwards. */
  heightStart: number;
  /** The height from which down it is at its thickest. */
  heightEnd: number;
  /** How far away the linear fog that the one by height has with it begins. */
  linearStart: number;
  /** How far away that one is at its thickest. */
  linearEnd: number;
  /** How thick the fog gets at most, 0 to 1; Classic does not go by it. */
  most: number;
};

/** The map that was opened or read again. */
export type MapInfo = {
  /** The map folder's name, or the archive's file name (`Arena.w3x`). */
  name: string;
  /** The map folder's or the archive file's full path. */
  path: string;
  /** True for an archive (`.w3x`, `.w3m`), false for a folder. */
  archive: boolean;
  /** The map's name from its info file (Scenario > Map Properties); null when it has none. */
  title: string | null;
  /** True for a Frozen Throne map, false for a Reign of Chaos one; null when its info file does not say. */
  expansion: boolean | null;
  /** Its game data option; null when its info file does not say. */
  options: MapOptions | null;
  /** What was wrong with its files. */
  problems: string[];
};

/** What a map's scripts are in. */
export type MapLanguage = "jass" | "lua";

/** The map's game data option, World Editor's Data Set and Data Version, and the tables the game reads under it (seen in the game, 2026-10-18). */
export type MapOptions = {
  /** World Editor's name for the data set: Default, Custom or Melee. */
  dataSet: string;
  /** World Editor's name for the data version: Reign of Chaos, Frozen Throne or Forsaken Kingdom. */
  dataVersion: string;
  /** The tables the game takes the standard values from: `base`, `custom_v0`, `custom_v1` or `melee_v0`. */
  values: string;
  /** The tables that decide which standard objects exist, named the same way. */
  objects: string;
};

/** What the user can point at on the map to fill a parameter. */
export type MapPick = "unit" | "item" | "destructable" | "region" | "camera" | "point";

/** A rectangle in the game's coordinates. */
export type MapRect = {
  /** Its left edge. */
  left: number;
  /** Its bottom edge. */
  bottom: number;
  /** Its right edge. */
  right: number;
  /** Its top edge. */
  top: number;
};

/** Where the open map stands. */
export type MapState = {
  /** True when there are edits that are not saved. */
  dirty: boolean;
  /** True when there is an edit to undo. */
  canUndo: boolean;
  /** True when there is an undone edit to make again. */
  canRedo: boolean;
  /** Each subject's part of the map, by the subject's name (`objects`). */
  parts: Record<string, PartState>;
};

/** What any message can fail with, whatever its subject. */
export type MessageError = "unknownMessage" | "badRequest" | "failed";

/** A field's standard value in one graphics mode. */
export type ModeValue = {
  /** The value. */
  value: string;
  /** How World Editor shows the file that it is (FieldView.FileNames). */
  fileNames: string | null;
};

/** A function's new place. */
export type MoveFunctionArgs = {
  /** The id of the trigger it is in. */
  trigger: number;
  /** The function. */
  path: string;
  /** The id of the trigger it goes to, which can be the same. */
  target: number;
  /** Where it goes there, counted without itself. */
  place: FunctionPlace;
};

/** An item's new place in the tree. */
export type MoveItemArgs = {
  /** Its id. */
  id: number;
  /** The id of the category it goes into. */
  parent: number;
  /** Its place among what is there, counted without itself. */
  index: number;
};

/** A field's new value. */
export type NewValue = {
  /** The field's id. */
  field: string;
  /** The level, from 1, for a field of each level; 0 for any other. */
  level: number;
  /** The value, as the user typed it; null to put the standard value back. */
  value: string | null;
};

/** An object. */
export type ObjectArgs = {
  /** Its kind. */
  kind: Kind;
  /** Its id. */
  id: string;
};

/** An object whose fields name another one. */
export type ObjectUser = {
  /** Its kind. */
  kind: Kind;
  /** Its id. */
  id: string;
  /** Its name, as the tree shows it. */
  name: string;
  /** The labels of the fields that name the other object, once each, in the order of the fields. */
  fields: string[];
};

/** One object with every field that applies to it, resolved against the map and the standard data. */
export type ObjectView = {
  /** The kind. */
  kind: Kind;
  /** The object's id. */
  id: string;
  /** For a custom object, the standard object it is based on; null for a standard object. */
  baseId: string | null;
  /** The name: the map's when it changes the name, else the standard one. */
  name: string;
  /** Where the object comes from, broadest first: the kind (`Unit`), for a hero or a building that type, the standard object, and for a custom object the object itself. A link that is not an object has the id "". */
  chain: ChainLink[];
  /** The number of levels (variations for a doodad): the map's level count when it changes it, else the standard one; 0 for kinds without levels. */
  levels: number;
  /** Why the object cannot be edited; null when it can. */
  readOnly: string | null;
  /** The fields, in the kind's field order; a per-level field once for each level. */
  fields: FieldView[];
};

/** Why a message about the map's objects is refused. */
export type ObjectsError = "noObject" | "noField" | "notNumber" | "badValue" | "badText" | "readOnly" | "idInvalid" | "idTaken";

/** What `map.open` takes. */
export type OpenArgs = {
  /** The map: a folder, a Moonwell project's folder, or an archive file. */
  path: string;
  /** True to drop the open map's unsaved edits. */
  discard?: boolean;
};

/** What a parameter can be set to. */
export type ParameterChoices = {
  /** The name of its type. */
  type: string;
  /** The values its type has names for. */
  presets: Choice[];
  /** The variables, and the things on the map. */
  variables: Choice[];
  /** The functions, by their titles. */
  functions: Choice[];
  /** Whether it takes a value that is typed in. */
  value: boolean;
  /** The kind of the object whose id that value is; null for any other value. */
  object: Kind | null;
  /** What a click on the map can give it; null for nothing. */
  pick: MapPick | null;
};

/** What a parameter holds. */
export type ParameterKind = "preset" | "variable" | "function" | "value" | "none";

/** A parameter of a function. */
export type ParameterView = {
  /** Where it is in the trigger, for the messages about it. */
  path: string;
  /** What the sentence calls it (Time); empty for an array's index. */
  name: string;
  /** What it holds. */
  kind: ParameterKind;
  /** What the map's file has: a named value's key, a variable's or function's name, or what was typed. */
  value: string;
  /** What it holds, as shown. */
  text: string;
  /** A typed value as its box starts: not rounded, and a text of the strings file as that text. Else empty. */
  typed: string;
  /** The function it holds; null for the other kinds. */
  function: FunctionView | null;
  /** The index, when it holds an array; else null. */
  index: ParameterView | null;
};

/** Where one subject's part of the open map stands. */
export type PartState = {
  /** Goes up with every change to it, an undo's and a redo's too, and is never one a part had before, whatever map was open: a page that shows it reads it again when this is another one than it read. */
  version: number;
  /** How many of its things (objects) differ from the map as opened or last saved. */
  changes: number;
};

/** A place for the function that was copied. */
export type PasteFunctionArgs = {
  /** The trigger's id. */
  trigger: number;
  /** Where it goes. */
  place: FunctionPlace;
};

/** A thing placed on the map, as the view draws and picks it. */
export type PlacedThing = {
  /** Its number, from 1, in the order of the list: the doodad file's, then the unit file's. */
  number: number;
  /** What it is. */
  kind: ThingKind;
  /** Its type's id, `hfoo`. */
  typeId: string;
  /** Its type's name; its id when neither the map nor the game has such a type. */
  name: string;
  /** The name triggers use for it, `gg_unit_hfoo_0001`; null for a doodad and a start location. */
  ref: string | null;
  /** Where it stands. */
  x: number;
  /** Where it stands. */
  y: number;
  /** Where it stands: on the ground or, if it floats, on the water, plus a unit's fly height; a doodad or destructable at its file's z where its state says so. */
  z: number;
  /** Its facing in radians, counter-clockwise from east. */
  facing: number;
  /** Its scale along x. */
  scaleX: number;
  /** Its scale along y. */
  scaleY: number;
  /** Its scale along z. */
  scaleZ: number;
  /** Its model's path, as object data writes it; null for a marker (no such type, or one with no model). */
  model: string | null;
  /** The texture its model's replaceable texture takes (a tree's); null for none. */
  texture: string | null;
  /** The player whose colour its team colour takes, 0 for player 1; -1 for none. */
  player: number;
  /** The player who owns it, 0 for player 1; -1 for none. */
  owner: number;
  /** Its tint, 0xRRGGBB. */
  tint: number;
  /** Which of its model's shapes it is. */
  variation: number;
  /** A unit's or an item's shadow image in Classic; null for none (those of buildings, gates and trees are in the scene's ground). */
  shadow: UnitShadow | null;
  /** Whether it is a destructable placed dead, a tree's stump. */
  dead: boolean;
  /** How far it is turned about its own x, in radians: a doodad as its file says, a unit with the ground. */
  roll: number;
  /** How far it is turned about its own y, in radians: a doodad as its file says, a unit with the ground. */
  pitch: number;
  /** The words its animations have in their names beside `stand`, `upgrade first` for a keep; empty for a plain one. */
  animation: string;
  /** The picture a building lays on the ground under it; null for none. */
  under: GroundPicture | null;
};

/** A map that was opened lately. */
export type RecentMap = {
  /** The map folder's or the archive file's path. */
  path: string;
  /** Whether it is still there. */
  found: boolean;
};

/** A region, as the view draws and picks it. */
export type RegionMark = {
  /** Its name. */
  name: string;
  /** The name triggers use for it, `gg_rct_Spawn`. */
  ref: string;
  /** Its left edge. */
  left: number;
  /** Its bottom edge. */
  bottom: number;
  /** Its right edge. */
  right: number;
  /** Its top edge. */
  top: number;
  /** Its colour, 0xRRGGBB. */
  color: number;
  /** Its creation number, which a waygate names. */
  creation: number;
  /** Its weather effect's id, `RAhr`; empty for none. */
  weather: string;
  /** The name of its ambient sound, one of the map's sounds; empty for none. */
  sound: string;
};

/** What `map.reload` takes. */
export type ReloadArgs = {
  /** True to drop its unsaved edits. */
  discard?: boolean;
};

/** An item's new name. */
export type RenameItemArgs = {
  /** Its id. */
  id: number;
  /** The name. */
  name: string;
};

/** What a save did. */
export type SaveReport = {
  /** The files written, by name (`war3map.w3u`), in the order written; empty when none changed. */
  written: string[];
  /** The backup folder: for a folder map it holds the previous bytes of the files written, for an archive the whole previous archive (`<archive name>.bak`, so the game's map list does not show it). Empty when there is none: nothing was written, or only files a folder map did not have. */
  backup: string;
  /** What the user should know about a save that worked; empty for nothing. */
  note: string;
};

/** What `window.scale` takes. */
export type ScaleArgs = {
  /** The size of the whole page, one of SettingsRules.Scales. */
  percent: number;
};

/** What the map view draws in a graphics mode, but for the placed things (`terrain.things`) and the ground's corners and tiles, which go as bytes. */
export type Scene = {
  /** The mode it is drawn in: the one asked for, or another when the map does not have that. */
  mode: GraphicsMode;
  /** The number `/terrain/ground` gives this scene's ground by. */
  ground: number;
  /** Corners a row; 0 when the map has no terrain. */
  columns: number;
  /** Rows of corners. */
  rows: number;
  /** The x of the first column. */
  left: number;
  /** The y of the first row. */
  bottom: number;
  /** The tileset's letter, `L`. */
  tileset: string;
  /** The ground textures, in the order the tiles' layers count them. */
  textures: TerrainTexture[];
  /** Each cliff type's texture, in the order the cliff pieces count them. */
  cliffTextures: string[];
  /** The cliff and ramp models. */
  cliffs: CliffPiece[];
  /** How the water looks. */
  water: WaterLook;
  /** The lights at noon. */
  lights: SceneLights;
  /** The regions. */
  regions: RegionMark[];
  /** The cameras. */
  cameras: CameraMark[];
  /** What of the map's files could not be read. */
  problems: string[];
  /** How much of the map is played on; null without its info. */
  bounds: MapBounds | null;
  /** The map's fog; null when it has none. */
  fog: MapFog | null;
  /** Whether what lies outside the playable area shows faintly in Reforged and Definitive Edition, as where the map's options have masked areas partially visible; else it is black there. */
  faintOutside: boolean;
};

/** One of the tileset's lights at noon. */
export type SceneLight = {
  /** The direction toward the light, a unit vector (x east, y north, z up). */
  toward: number[];
  /** The light's colour times its intensity: red, green and blue. */
  color: number[];
  /** The light's ambient intensity: in white in Classic, in its ambient colour in HD and Definitive Edition. */
  ambient: number[];
  /** How strongly the sky lights what the sun does not, in HD and Definitive Edition; 0 in Classic. */
  sky: number;
};

/** The tileset's lights at noon, as World Editor shows the map (its lighting set to Noon). */
export type SceneLights = {
  /** The terrain's light, for the ground and the cliffs. */
  terrain: SceneLight;
  /** The units' light, for every placed thing's model. */
  units: SceneLight;
  /** For HD and Definitive Edition, the environment map's path; empty in Classic, or without one. */
  sky: string;
  /** The one the water mirrors. */
  waterSky: string;
};

/** A piece of a function's sentence: text, or the place of an argument. */
export type SentencePart = {
  /** The text, or the argument's name (`Time`). */
  text: string;
  /** The argument's number from 0; null for text. */
  argument: number | null;
};

/** New values of an object's fields, set as one edit. */
export type SetArgs = {
  /** The object's kind. */
  kind: Kind;
  /** The object's id. */
  id: string;
  /** The values. When one is refused, none is set. */
  values: NewValue[];
};

/** The new text of a script, or of a trigger that is text. */
export type SetCodeArgs = {
  /** Its id. */
  id: number;
  /** The text. */
  code: string;
};

/** A card folded or unfolded. */
export type SetFoldedArgs = {
  /** Its item's id. */
  id: number;
  /** Whether it shows only its title bar. */
  folded: boolean;
  /** Where the grid's cards are: a card has to have a place to be folded. */
  places: CardMove[];
};

/** The map's own script; what is left out stays. */
export type SetHeaderArgs = {
  /** The comment on it. */
  comment?: string | null;
  /** Its text. */
  code?: string | null;
};

/** What changes about a trigger. */
export type SetOptionsArgs = {
  /** Its id. */
  id: number;
  /** What changes; what is left out stays. */
  options: TriggerOptions;
};

/** A parameter's new value. */
export type SetParameterArgs = {
  /** The trigger's id. */
  trigger: number;
  /** The parameter. */
  path: string;
  /** What it holds now. */
  kind: ParameterKind;
  /** The key of a named value, the name of a variable or function, or what was typed. */
  value: string;
};

/** Where cards were put. */
export type SetPlacesArgs = {
  /** The cards. */
  places: CardMove[];
};

/** What a variable becomes. */
export type SetVariableArgs = {
  /** Its id. */
  id: number;
  /** All about it. */
  variable: VariableInput;
};

/** A file that was saved or deleted, by the editor or another program. */
export type SettingsChange = {
  /** Its place in the folder: `settings.json`, `hotkeys.json` or `themes/name.json`. */
  file: string;
  /** Its text now; null when it was deleted. */
  text: string | null;
};

/** Why a message about the settings is refused. */
export type SettingsError = "settingsFile";

/** The files of the `.moonwell` folder, as the page starts from them. */
export type SettingsFiles = {
  /** The folder's path. */
  folder: string;
  /** The text of `settings.json`; null when it is not there or unreadable. */
  settings: string | null;
  /** The text of `hotkeys.json`; null when it is not there or unreadable. */
  hotkeys: string | null;
  /** The text of `state.json`; null when it is not there or unreadable. */
  state: string | null;
  /** The user's own themes. */
  themes: ThemeText[];
  /** The files that are there but could not be read, by their place in the folder. */
  unreadable: string[];
};

/** The models the game lays along the water's shore, particle emitters all. */
export type ShoreLook = {
  /** The model for a tile the shore runs straight through (`shoreSFile`). */
  straight: string;
  /** The model for a corner of water between land (`shoreICFile`). */
  inside: string;
  /** The model for a corner of land between water (`shoreOCFile`). */
  outside: string;
};

/** What `settings.show` takes. */
export type ShowArgs = {
  /** The place in the folder to open in the program the computer has for it: `themes`, or a file the page may write; null for the folder itself. */
  place?: string | null;
};

/** A ground texture: a sheet of 4 by 4 pieces, 8 by 4 when it has variations. */
export type TerrainTexture = {
  /** Its id in `TerrainArt\Terrain.slk`, `Ldrt`; `blight` for the blight. */
  tileId: string;
  /** Its game path, `TerrainArt\LordaeronSummer\Lords_Dirt.blp`. */
  path: string;
  /** Whether the sheet is twice as wide as it is high: 8 by 4 pieces, the right half variations. */
  extended: boolean;
};

/** A piece of a sentence. */
export type TextPart = {
  /** The text shown. */
  text: string;
  /** The parameter it shows; null for text. */
  parameter: ParameterView | null;
};

/** One of the user's own themes. */
export type ThemeText = {
  /** Its place in the folder (`themes/name.json`). */
  file: string;
  /** The file's text. */
  text: string;
};

/** What kind of thing is placed. */
export type ThingKind = "unit" | "item" | "startLocation" | "destructable" | "doodad";

/** One object in a kind's tree: a custom object of the map, or one of the game's standard objects. */
export type TreeEntry = {
  /** The object's id (`h000`, `hfoo`). */
  id: string;
  /** For a custom object, the standard object it is based on; null for a standard object. */
  baseId: string | null;
  /** The name: the map's when it changes the name, else the standard one. */
  name: string;
  /** World Editor's suffix (`(Evil)`), resolved like the name; empty when it has none. */
  suffix: string;
  /** Where the object sits in the tree, as World Editor names its folders: for a custom object `Custom`, then the folders a standard object with its values sits in (`["Custom", "Human", "Melee", "Units"]`); for a standard unit its race, `Melee` or `Campaign`, then `Units`, `Buildings`, `Heroes` or `Special`; for an item its class, for a destructable or a doodad its category, for an ability its race then `Units`, `Heroes` or `Items`, for a buff its race then `Buffs` or `Effects`, for an upgrade its race (see `Folders`). */
  path: string[];
  /** True when the map has a modification of the object. */
  changed: boolean;
  /** The path of its icon (its Art - Icon field: the map's when it changes it, else the standard one); empty for a kind without icons (destructables, doodads) or none. */
  icon: string;
  /** The icon in each graphics mode when it differs by mode; null when it does not. */
  iconModes: Partial<Record<GraphicsMode, string>> | null;
  /** True for a standard object World Editor does not show; it is in the Hidden folder. */
  hidden: boolean;
};

/** An item of the trigger tree. */
export type TreeItem = {
  /** Its id. */
  id: number;
  /** The id of the category it is in; null for the map itself. */
  parent: number | null;
  /** What it is. */
  kind: TriggerItemKind;
  /** Its name. */
  name: string;
  /** False for a trigger that is switched off. */
  enabled: boolean;
  /** Whether World Editor shows a category open. */
  expanded: boolean;
};

/** What an item of the trigger tree is. */
export type TriggerItemKind = "root" | "category" | "trigger" | "custom" | "script" | "comment" | "variable";

/** What changes about a trigger; each left out stays as it is. */
export type TriggerOptions = {
  /** Whether it is enabled. */
  enabled?: boolean | null;
  /** Whether it is on when the game starts. */
  initiallyOn?: boolean | null;
  /** Whether a trigger that is text runs when the game starts. */
  runOnInit?: boolean | null;
  /** Its comment. */
  description?: string | null;
};

/** The trigger editor's tree, and what else there is one of in a map. */
export type TriggerTree = {
  /** The map, then every item, each with the category it is in, in their order. */
  items: TreeItem[];
  /** Why the triggers cannot be edited; null when they can. */
  problem: string | null;
  /** The comment on the map's own script. */
  headerComment: string;
  /** The map's own script. */
  headerCode: string;
  /** What its scripts are in. */
  language: MapLanguage;
};

/** A trigger, a script or a comment. */
export type TriggerView = {
  /** Its id. */
  id: number;
  /** What it is. */
  kind: TriggerItemKind;
  /** Its name. */
  name: string;
  /** Its comment. */
  description: string;
  /** Whether it is enabled. */
  enabled: boolean;
  /** Whether it is on when the game starts. */
  initiallyOn: boolean;
  /** Whether a trigger that is text runs when the game starts. */
  runOnInit: boolean;
  /** Its events. */
  events: FunctionView[];
  /** Its conditions. */
  conditions: FunctionView[];
  /** Its actions. */
  actions: FunctionView[];
  /** The text of a script, or of a trigger that is text; null for the other kinds. */
  code: string | null;
};

/** Why a message about the map's triggers is refused. */
export type TriggersError = "noCatalog" | "triggersReadOnly" | "notThere" | "badName" | "nameTaken" | "badTriggerValue" | "badTriggerText" | "badPlace";

/** A unit's shadow image, the picture Classic lays flat on the ground under it (`ushu`, `ushx`, `ushy`, `ushw`, `ushh`, `ushr`). */
export type UnitShadow = {
  /** The picture's path, `ReplaceableTextures\Shadows\Shadow.blp`. */
  texture: string;
  /** How far right of the picture's left edge the unit stands. */
  x: number;
  /** How far up from the picture's bottom edge the unit stands. */
  y: number;
  /** The picture's width. */
  width: number;
  /** The picture's height. */
  height: number;
  /** Whether it lies on the water over the ground too, as an item's does not (seen in 3.0.1). */
  onWater: boolean;
};

/** What a variable is. */
export type VariableInput = {
  /** Its name: a letter, then letters, digits and `_`, which is not the last. */
  name: string;
  /** Its type's key. */
  type: string;
  /** Whether it is an array. */
  isArray: boolean;
  /** An array's size; not looked at for any other. */
  size: number;
  /** What it starts with, as the map's file has it; empty for what its type starts with. */
  initial: string;
};

/** A type a variable can have. */
export type VariableType = {
  /** Its key. */
  key: string;
  /** Its name. */
  title: string;
  /** The values it has names for, which such a variable can start with. */
  presets: Choice[];
  /** Whether it can start with a value that is typed in. */
  value: boolean;
  /** The kind of the object whose id that value is; null for any other value. */
  object: Kind | null;
};

/** A variable. */
export type VariableView = {
  /** Its id. */
  id: number;
  /** Its name. */
  name: string;
  /** Its type's key. */
  type: string;
  /** Its type's name. */
  typeTitle: string;
  /** Whether it is an array. */
  isArray: boolean;
  /** An array's size. */
  size: number;
  /** What it starts with, as the map's file has it; empty for what its type starts with. */
  initial: string;
  /** That as shown. */
  initialText: string;
};

/** How the map is to be shown. */
export type ViewArgs = {
  /** The graphics mode chosen. */
  mode: GraphicsMode;
};

/** How the tileset's water looks, from `TerrainArt\Water.slk`, and the map's own settings for it. */
export type WaterLook = {
  /** The water texture's path without its frame number: `ReplaceableTextures\Water\Water`, or that in the tileset's own module of the game's files, `_Tilesets/I.w3mod:ReplaceableTextures\Water\Water`. */
  texture: string;
  /** How many frames the texture has (`Water00` to `Water44`). */
  frames: number;
  /** The shallowest water's colour, 0xAARRGGBB. */
  shallowMin: number;
  /** The colour where shallow water ends, 0xAARRGGBB. */
  shallowMax: number;
  /** The colour where deep water begins, 0xAARRGGBB. */
  deepMin: number;
  /** The deepest water's colour, 0xAARRGGBB. */
  deepMax: number;
  /** How many of its frames it plays a second (`texRate`). */
  rate: number;
  /** The foam along its shore; null without the models' names. */
  shore: ShoreLook | null;
  /** Whether Classic lights it (`lighting`): not Felwood's, Dungeon's and Underground's, which keep their colours. */
  lit: boolean;
  /** How Reforged and Definitive Edition draw it; null for their defaults. */
  hd: HdWater | null;
  /** The map's water colour, which tints those four, 0xAARRGGBB; white without one. */
  tint: number;
};

/** The colours the window has from the page's theme, each `#rrggbb`. */
export type WindowColors = {
  /** What is between the page's panels: the window's background until the page has painted. */
  gutter: string;
  /** The panels' border, for the window's frame. */
  border: string;
};

/** How the window is. */
export type WindowState = {
  /** Whether it is maximized. */
  maximized: boolean;
};

/** What `settings.write` takes. */
export type WriteArgs = {
  /** The file's place in the folder, one of SettingsRules.Writable. */
  file: string;
  /** Its new text. */
  text: string;
};
