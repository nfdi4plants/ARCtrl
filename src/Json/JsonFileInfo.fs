namespace ARCtrl.Json

open Thoth.Json.Core

/// Information about the json format and the file type, written to the top level of ARCtrl default and compressed json files.
///
/// ISA-Json and RO-Crate json do not contain this information, as they are specified by their own schemas.
module JsonFileInfo =

    [<Literal>]
    let JsonTypeKey = "jsonType"

    [<Literal>]
    let FileTypeKey = "fileType"

    module JsonType =

        [<Literal>]
        let ARCtrl = "arctrl"

        [<Literal>]
        let Compressed = "compressed"

    module FileType =

        [<Literal>]
        let Assay = "assay"

        [<Literal>]
        let Study = "study"

        [<Literal>]
        let Investigation = "investigation"

        [<Literal>]
        let Template = "template"

        [<Literal>]
        let Workflow = "workflow"

        [<Literal>]
        let Run = "run"

        [<Literal>]
        let Datamap = "datamap"

    /// Encodes the given fields as json object, with json type and file type as the first fields.
    let encodeObject (jsonType : string) (fileType : string) (fields : (string * IEncodable) list) =
        (JsonTypeKey, Encode.string jsonType)
        :: (FileTypeKey, Encode.string fileType)
        :: fields
        |> Encode.object

    /// Reads json type and file type from the top level of a json object.
    ///
    /// Both are optional, as json written by earlier ARCtrl versions, ISA-Json and RO-Crate json do not contain this information.
    let decoder : Decoder<{| JsonType : string option; FileType : string option |}> =
        Decode.oneOf [
            Decode.object (fun get ->
                {|
                    JsonType = get.Optional.Field JsonTypeKey Decode.string
                    FileType = get.Optional.Field FileTypeKey Decode.string
                |}
            )
            // json which is not an object, e.g. a collection of templates
            Decode.succeed {| JsonType = None; FileType = None |}
        ]
