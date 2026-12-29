# FFStore

FFStore stands for **FakeFilm Store**. It is a Blazor application that can generate an unlimited amount of fictional film data.

To build and run FFStore, you need:

- FFmpeg installed on the host machine.
- Video assets for each film genre. Place them in the `assets/videos/` directory inside the project. Video files should be organized into subdirectories named after their respective film genres.

Due to the limitations of free hosting providers, I had to create a standalone Python executable that is invoked directly by the FFStore application (build_trailer).

I know this isn't the ideal solution, but most free hosting providers don't allow installing additional system dependencies or executing Python scripts directly.

You can find the source code of the executable (the original Python script) here: https://pastebin.com/aQFAg7uy