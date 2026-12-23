// Written by tools/MoonwellEditor.Contract of moonwell-editor-core from its C# types. Do not edit it.

/** Each subject's messages. On the wire a message is named by both: `objects.tree`. */
export type Bridge = {
  /** The game's standard data, loaded in the background from the Warcraft III folder. A map can be opened once it is there. */
  gameData: {
    commands: {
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
  /** The game's and the open map's pictures, which the page loads by address. */
  assets: {
    commands: Record<never, never>;
    tells: Record<never, never>;
    events: Record<never, never>;
    files: {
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
      object: { args: ObjectArgs; answer: ObjectView };
      set: { args: SetArgs; answer: ObjectView };
      tree: { args: KindArgs; answer: TreeEntry[] };
    };
    tells: Record<never, never>;
    events: Record<never, never>;
    files: Record<never, never>;
    errors: ObjectsError;
  };
};

/** Every code a message can be refused with. */
export type ErrorCode = MessageError | Bridge[keyof Bridge]["errors"];

/** What both sides know about objects. */
export declare const objectRules: {
  /** The kinds of object, in the order of World Editor's tabs. */
  readonly kinds: readonly Kind[];
};

/** What `map.ask` takes. */
export type AskArgs = {
  /** True to ask for an archive, false for a folder. */
  archive: boolean;
};

/** What game file a field names. */
export type AssetKind = "icon" | "model" | "texture";

/** One link of an object's chain. */
export type ChainLink = {
  /** What the link is called (`Unit`, `Paladin`). */
  name: string;
  /** The object's id, or "" for a link that is not an object (the kind, a hero, a building). */
  id: string;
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
  /** For a `choice` field, the key of its list of values; null for other types. */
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
  modes: Partial<Record<GraphicsMode, string>> | null;
  /** What game file the field names; null for none. */
  asset: AssetKind | null;
  /** The metadata's type as written (`model`, `soundLabel`), which says how World Editor shows the field; null when not known. */
  meta: string | null;
  /** An ability's data field letter as a number (`DataA` is 1), which its tooltips name it by (`<AHbz,DataA1>`); 0 for any other field. */
  data: number;
  /** The most characters World Editor's box takes for the text (a tooltip's 2048, an extended tooltip's 8191); null for none. */
  maxLength: number | null;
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

/** What `/assets/icon` takes: any texture, which it gives as PNG. */
export type IconArgs = {
  /** Its path as object data writes it (`ReplaceableTextures\CommandButtons\BTNFootman.blp`). */
  path: string;
  /** The graphics mode it is shown in. */
  mode?: GraphicsMode;
};

export type Kind = "unit" | "item" | "destructable" | "doodad" | "ability" | "buff" | "upgrade";

/** A kind of object. */
export type KindArgs = {
  /** The kind. */
  kind: Kind;
};

/** What an object list or reference holds. */
export type ListOf = "ability" | "unit" | "item" | "upgrade" | "buff" | "object";

/** Why a message about the open map is refused. */
export type MapError = "noMap" | "unsaved" | "changedOnDisk" | "mapFile";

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
  /** What was wrong with its files. */
  problems: string[];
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

/** An object. */
export type ObjectArgs = {
  /** Its kind. */
  kind: Kind;
  /** Its id. */
  id: string;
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
export type ObjectsError = "noObject" | "noField" | "notNumber" | "badValue" | "badText" | "readOnly";

/** What `map.open` takes. */
export type OpenArgs = {
  /** The map: a folder, a Moonwell project's folder, or an archive file. */
  path: string;
  /** True to drop the open map's unsaved edits. */
  discard?: boolean;
};

/** Where one subject's part of the open map stands. */
export type PartState = {
  /** Goes up with every change to it, an undo's and a redo's too, and is never one a part had before, whatever map was open: a page that shows it reads it again when this is another one than it read. */
  version: number;
  /** How many of its things (objects) differ from the map as opened or last saved. */
  changes: number;
};

/** What `map.reload` takes. */
export type ReloadArgs = {
  /** True to drop its unsaved edits. */
  discard?: boolean;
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

/** A field of an object and its new value. */
export type SetArgs = {
  /** The object's kind. */
  kind: Kind;
  /** The object's id. */
  id: string;
  /** The field's id. */
  field: string;
  /** The level, from 1, for a field of each level; 0 for any other. */
  level: number;
  /** The value, as the user typed it. */
  value: string;
};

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
