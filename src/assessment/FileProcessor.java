package assessment;

import java.io.IOException;
import java.nio.file.Files;
import java.nio.file.Paths;
import java.util.List;
import java.util.concurrent.CopyOnWriteArrayList;
import java.util.stream.IntStream;

public class FileProcessor {

    private static final List<String> lines = new CopyOnWriteArrayList<>();

    public static void main(String[] args) throws IOException {
        IntStream.rangeClosed(1, 10)
                .parallel()
                .forEach(i -> {
                    try {
                        Files.lines(Paths.get("data.txt"))
                                .map(String::toUpperCase)
                                .forEach(lines::add);
                    } catch (IOException e) {
                        throw new RuntimeException("Erro ao ler o arquivo data.txt", e);
                    }
                });

        System.out.println("Lines processed: " + lines.size());
    }
}
