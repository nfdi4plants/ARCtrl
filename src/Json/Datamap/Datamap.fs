namespace ARCtrl.Json

open Thoth.Json.Core

open ARCtrl
open ARCtrl.Process
open ARCtrl.Helper
open Conversion

open CellTable
open OATable
open StringTable


module Datamap = 

    let private encoderFields (dm: Datamap) =
        [
            "dataContexts", dm.DataContexts |> Seq.map DataContext.encoder |> Encode.seq
        ]

    let encoder (dm: Datamap) =
        encoderFields dm
        |> Encode.object

    /// Encodes the datamap as json file: json type and file type are added to the top level of the json object.
    let fileEncoder (dm: Datamap) =
        encoderFields dm
        |> JsonFileInfo.encodeObject JsonFileInfo.JsonType.ARCtrl JsonFileInfo.FileType.Datamap

    let decoder : Decoder<Datamap> =
        Decode.object (fun get ->
            let dataContexts = get.Required.Field "dataContexts" (Decode.resizeArray DataContext.decoder)
            Datamap(dataContexts)
        )   


    let encoderCompressed (stringTable : StringTableMap) (oaTable : OATableMap) (cellTable : CellTableMap) (dm: Datamap)  =
        encoder dm

    let decoderCompressed (stringTable : StringTableArray) (oaTable : OATableArray) (cellTable : CellTableArray)  : Decoder<Datamap> =
        decoder
        //Decode.map (fun (t : ArcTable) -> Datamap(t.Headers,t.Values)) (ArcTable.decoderCompressed stringTable oaTable cellTable)

    //module ROCrate =

    //    let encodeVariableM