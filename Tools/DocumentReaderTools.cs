using System.Collections.Concurrent;
using System.ComponentModel;
using Microsoft.Extensions.Logging;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace McpTest.Tools;

public class DocumentReaderTools(ILogger<DocumentReaderTools> logger)
{
    private static readonly ConcurrentDictionary<string, string> DocumentContents = new(new Dictionary<string, string>
    {
        { "deposition.md", "This deposition covers the testimony of Angela Smith, P.E." },
        { "report.pdf", "The report details the state of a 20m condenser tower." },
        { "financials.docx", "These financials outline the project's budget and expenditures" },
        { "outlook.pdf", "This document presents the projected future performance of the system" },
        { "plan.md", "The plan outlines the steps for the project's implementation." },
        { "spec.txt", "These specifications define the technical requirements for the equipment" }
    });

    [McpServerTool]
    [Description("Lists every document in the in-memory store. Returns a dictionary where the key is the document name (for example plan.md) and the value is its current text. Takes no arguments. Use it to discover which document names exist before calling read_document or edit_document.")]
    public Dictionary<string, string> GetAllDocuments()
    {
        return DocumentContents.ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
    }

    [McpServerTool]
    [Description("Returns the current text of one document from the in-memory store. Fails with an error if no document has that name; call get_all_documents to see the valid names.")]
    public string ReadDocument([Description("Exact name of the document as listed by get_all_documents, for example 'plan.md'. This is a key in the store, not a file path on disk.")] string path)
    {
        logger.LogInformation("Reading document at path: {Path}", path);
        return DocumentContents.TryGetValue(path, out var content)
            ? content
            : throw new McpException($"Document not found: {path}");
    }

    [McpServerTool]
    [Description("Replaces the whole text of a document in the in-memory store with the given text and returns the new text. If the name does not exist yet, a new document is created. Changes live only while the server runs and are lost on restart.")]
    public string EditDocument(
        [Description("Name of the document to overwrite or create, for example 'plan.md'. This is a key in the store, not a file path on disk.")] string path,
        [Description("The complete new text of the document. It replaces the old text entirely, it is not appended.")] string newContent)
    {
        logger.LogInformation("Editing document at path: {Path}", path);
        DocumentContents[path] = newContent;
        return newContent;
    }
}