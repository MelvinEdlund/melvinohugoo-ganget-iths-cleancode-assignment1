
using CrmApp;

namespace CrmApp.Tests;

public class NoteServiceTests
{
    [Fact]
    public void Note_service_can_add_and_delete_notes()
    {
        // Arrange
        var repository = new InMemoryCrmRepository(
            new List<Customer>(),
            new List<Note>()
        );

        INoteService noteService = new CrmService(repository);

        var note = new Note
        {
            CustomerId = 1,
            Text = "Ring kunden",
            Due = DateTime.Today
        };

        // Act
        noteService.AddNote(note);

        // Assert
        Assert.Single(noteService.GetNotes());
        Assert.Equal("Ring kunden", noteService.GetNotes()[0].Text);

        // Act
        noteService.DeleteNote(note.Id);

        // Assert
        Assert.Empty(noteService.GetNotes());
    }
}
